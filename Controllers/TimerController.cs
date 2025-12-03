using System;
using System.Collections.Generic;
using System.Timers;
using PomodoroGamificado.Models;
using PomodoroGamificado.Models.Enums;
using PomodoroGamificado.Patterns.Observer;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento do timer Pomodoro
    /// </summary>
    public class TimerController
    {
        private Sessao? _sessaoAtual;
        private readonly List<IObservador> _observadores;
        private System.Timers.Timer? _temporizador;
        private int _segundosRestantes;
        private bool _pausado;

        public Sessao? SessaoAtual
        {
            get
            {
                return _sessaoAtual;
            }
        }

        public int SegundosRestantes
        {
            get
            {
                return _segundosRestantes;
            }
        }

        public bool EstaRodando
        {
            get
            {
                if (_temporizador != null)
                {
                    return _temporizador.Enabled;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool EstaPausado
        {
            get
            {
                return _pausado;
            }
        }

        public TimerController()
        {
            _observadores = new List<IObservador>();
            _pausado = false;
        }

        /// <summary>
        /// Adiciona um observador para receber notificações
        /// </summary>
        public void AdicionarObservador(IObservador observador)
        {
            if (!_observadores.Contains(observador))
            {
                _observadores.Add(observador);
            }
        }

        /// <summary>
        /// Remove um observador
        /// </summary>
        public void RemoverObservador(IObservador observador)
        {
            _observadores.Remove(observador);
        }

        /// <summary>
        /// Notifica todos os observadores sobre um evento
        /// </summary>
        private void NotificarObservadores(string evento, object? dados = null)
        {
            foreach (var observador in _observadores)
            {
                observador.Notificar(evento, dados);
            }
        }

        /// <summary>
        /// Inicia uma sessão do tipo especificado
        /// </summary>
        public void IniciarSessao(TipoSessao tipo, Tarefa? tarefa = null)
        {
            if (_sessaoAtual != null && EstaRodando)
            {
                throw new InvalidOperationException("Já existe uma sessão em andamento.");
            }

            // Criar sessão diretamente usando valores de Configuracao
            var configuracao = Configuracao.ObterInstancia();
            
            // Criar a sessão apropriada baseada no tipo
            switch (tipo)
            {
                case TipoSessao.Trabalho:
                    _sessaoAtual = new SessaoTrabalho(configuracao.TempoTrabalho);
                    break;
                case TipoSessao.PausaCurta:
                    _sessaoAtual = new SessaoPausaCurta(configuracao.TempoPausaCurta);
                    break;
                case TipoSessao.PausaLonga:
                    _sessaoAtual = new SessaoPausaLonga(configuracao.TempoPausaLonga);
                    break;
                default:
                    throw new ArgumentException("Tipo de sessão inválido");
            }
            
            if (_sessaoAtual is SessaoTrabalho)
            {
                SessaoTrabalho sessaoTrabalho = (SessaoTrabalho)_sessaoAtual;
                if (tarefa != null)
                {
                    sessaoTrabalho.Tarefa = tarefa;
                }
            }

            _sessaoAtual.Iniciar();
            _segundosRestantes = _sessaoAtual.DuracaoSegundos;
            _pausado = false;

            IniciarTemporizador();
            NotificarObservadores("SESSAO_INICIADA", _sessaoAtual);
        }

        /// <summary>
        /// Inicia o temporizador
        /// </summary>
        private void IniciarTemporizador()
        {
            _temporizador?.Stop();
            _temporizador?.Dispose();

            _temporizador = new System.Timers.Timer(1000); // 1 segundo
            _temporizador.Elapsed += Temporizador_Tick;
            _temporizador.AutoReset = true;
            _temporizador.Start();
        }

        /// <summary>
        /// Evento do temporizador (executado a cada segundo)
        /// </summary>
        private void Temporizador_Tick(object? sender, ElapsedEventArgs e)
        {
            if (_pausado) return;

            _segundosRestantes--;

            if (_segundosRestantes <= 0)
            {
                FinalizarSessao();
            }
            else
            {
                NotificarObservadores("TICK", _segundosRestantes);
            }
        }

        /// <summary>
        /// Pausa a sessão atual
        /// </summary>
        public void PausarSessao()
        {
            if (_temporizador != null && _temporizador.Enabled && !_pausado)
            {
                _pausado = true;
                NotificarObservadores("SESSAO_PAUSADA");
            }
        }

        /// <summary>
        /// Retoma a sessão pausada
        /// </summary>
        public void RetomarSessao()
        {
            if (_pausado)
            {
                _pausado = false;
                NotificarObservadores("SESSAO_RETOMADA");
            }
        }

        /// <summary>
        /// Cancela a sessão atual
        /// </summary>
        public void CancelarSessao()
        {
            if (_temporizador != null)
            {
                _temporizador.Stop();
                _temporizador.Dispose();
                _temporizador = null;
            }

            if (_sessaoAtual != null)
            {
                NotificarObservadores("SESSAO_CANCELADA", _sessaoAtual);
                _sessaoAtual = null;
            }

            _pausado = false;
        }

        /// <summary>
        /// Finaliza a sessão atual
        /// </summary>
        private void FinalizarSessao()
        {
            if (_temporizador != null)
            {
                _temporizador.Stop();
                _temporizador.Dispose();
                _temporizador = null;
            }

            if (_sessaoAtual != null)
            {
                _sessaoAtual.Finalizar();
                int pontos = _sessaoAtual.CalcularPontos();

                // Verificar se completou todos os pomodoros da tarefa (se houver tarefa associada)
                bool completouTodosPomodoros = false;
                if (_sessaoAtual is SessaoTrabalho)
                {
                    SessaoTrabalho sessaoTrabalho = (SessaoTrabalho)_sessaoAtual;
                    if (sessaoTrabalho.Tarefa != null)
                    {
                        Tarefa tarefa = sessaoTrabalho.Tarefa;
                        completouTodosPomodoros = tarefa.PomodorosGastos >= tarefa.PomodorosEstimados;
                    }
                }

                // Salvar no histórico
                SalvarHistorico(_sessaoAtual);

                DadosSessaoFinalizada dadosFinalizados = new DadosSessaoFinalizada();
                dadosFinalizados.Sessao = _sessaoAtual;
                dadosFinalizados.Pontos = pontos;
                dadosFinalizados.CompletouTodosPomodoros = completouTodosPomodoros;

                NotificarObservadores("SESSAO_FINALIZADA", dadosFinalizados);

                _sessaoAtual = null;
            }

            _pausado = false;
        }

        /// <summary>
        /// Salva a sessão no histórico
        /// </summary>
        private void SalvarHistorico(Sessao sessao)
        {
            // Converter o tipo de sessão para texto
            string tipo;
            switch (sessao.Tipo)
            {
                case TipoSessao.Trabalho:
                    tipo = "Trabalho";
                    break;
                case TipoSessao.PausaCurta:
                    tipo = "Pausa Curta";
                    break;
                case TipoSessao.PausaLonga:
                    tipo = "Pausa Longa";
                    break;
                default:
                    tipo = "Desconhecido";
                    break;
            }

            string linhaInicio = "[" + sessao.DataInicio.ToString("yyyy-MM-dd HH:mm:ss") + "] SESSÃO INICIADA\n" +
                                "   Tipo: " + tipo + "\n" +
                                "   Duração Prevista: " + sessao.DuracaoSegundos.ToString() + " segundos";

            if (sessao is SessaoTrabalho)
            {
                SessaoTrabalho sessaoTrabalho = (SessaoTrabalho)sessao;
                if (sessaoTrabalho.Tarefa != null)
                {
                    linhaInicio += "\n   Tarefa: " + sessaoTrabalho.Tarefa.Titulo;
                }
            }

            string statusTexto = "";
            if (sessao.Completada)
            {
                statusTexto = "Completada";
            }
            else
            {
                statusTexto = "Incompleta";
            }

            string linhaFim = "\n[" + sessao.DataFim.Value.ToString("yyyy-MM-dd HH:mm:ss") + "] SESSÃO FINALIZADA\n" +
                             "   Tipo: " + tipo + "\n" +
                             "   Duração Real: " + sessao.DuracaoSegundos.ToString() + " segundos\n" +
                             "   Status: " + statusTexto + "\n" +
                             "   Pontos Ganhos: +" + sessao.CalcularPontos().ToString() + "\n" +
                             "   ────────────────────────────────────────────────\n";

            ArquivoService.EscreverHistorico(linhaInicio);
            ArquivoService.EscreverHistorico(linhaFim);
        }

        /// <summary>
        /// Formata o tempo restante como string (MM:SS)
        /// </summary>
        public string ObterTempoFormatado()
        {
            int minutos = _segundosRestantes / 60;
            int segundos = _segundosRestantes % 60;
            return minutos.ToString("D2") + ":" + segundos.ToString("D2");
        }
    }

    /// <summary>
    /// Classe para passar dados quando uma sessão é finalizada
    /// </summary>
    public class DadosSessaoFinalizada
    {
        public Sessao Sessao { get; set; }
        public int Pontos { get; set; }
        public bool CompletouTodosPomodoros { get; set; }
    }
}

