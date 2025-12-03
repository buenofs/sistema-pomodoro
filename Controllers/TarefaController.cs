using System.Collections.Generic;
using System.Linq;
using PomodoroGamificado.Models;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de tarefas
    /// </summary>
    public class TarefaController
    {
        private List<Tarefa> _tarefas;
        private const string CaminhoArquivoTarefas = "Data/tarefas.json";

        public List<Tarefa> Tarefas => _tarefas;

        public TarefaController()
        {
            CarregarTarefas();
        }

        /// <summary>
        /// Carrega as tarefas do arquivo
        /// </summary>
        private void CarregarTarefas()
        {
            _tarefas = JsonService.CarregarJson<List<Tarefa>>(CaminhoArquivoTarefas) ?? new List<Tarefa>();
            
            // Corrigir tarefas inconsistentes: se está marcada como concluída mas não completou os pomodoros
            bool necessitaSalvar = false;
            foreach (var tarefa in _tarefas)
            {
                if (tarefa.Concluida && tarefa.PomodorosGastos < tarefa.PomodorosEstimados)
                {
                    // Desmarcar como concluída se não completou os pomodoros
                    tarefa.Concluida = false;
                    tarefa.DataConclusao = null;
                    necessitaSalvar = true;
                }
            }
            
            // Salvar correções se houver alguma inconsistência
            if (necessitaSalvar)
            {
                SalvarTarefas();
            }
        }

        /// <summary>
        /// Salva as tarefas no arquivo
        /// </summary>
        private void SalvarTarefas()
        {
            JsonService.SalvarJson(_tarefas, CaminhoArquivoTarefas);
        }

        /// <summary>
        /// Cria uma nova tarefa
        /// </summary>
        public Tarefa CriarTarefa(string titulo, int pomodorosEstimados, string? descricao = null)
        {
            var tarefa = new Tarefa(titulo, pomodorosEstimados)
            {
                Descricao = descricao
            };

            var resultado = ValidadorService.ValidarTarefa(tarefa);
            if (!resultado.EstaValido)
            {
                throw new ArgumentException(string.Join("\n", resultado.Erros));
            }

            _tarefas.Add(tarefa);
            SalvarTarefas();
            return tarefa;
        }

        /// <summary>
        /// Atualiza uma tarefa existente
        /// </summary>
        public void AtualizarTarefa(Tarefa tarefa)
        {
            var resultado = ValidadorService.ValidarTarefa(tarefa);
            if (!resultado.EstaValido)
            {
                throw new ArgumentException(string.Join("\n", resultado.Erros));
            }

            SalvarTarefas();
        }

        /// <summary>
        /// Remove uma tarefa
        /// </summary>
        public void RemoverTarefa(int id)
        {
            _tarefas.RemoveAll(t => t.Id == id);
            SalvarTarefas();
        }

        /// <summary>
        /// Obtém uma tarefa por ID
        /// </summary>
        public Tarefa? ObterTarefa(int id)
        {
            return _tarefas.FirstOrDefault(t => t.Id == id);
        }

        /// <summary>
        /// Obtém tarefas pendentes
        /// </summary>
        public List<Tarefa> ObterTarefasPendentes()
        {
            return _tarefas.Where(t => !t.Concluida).ToList();
        }

        /// <summary>
        /// Obtém tarefas concluídas
        /// </summary>
        public List<Tarefa> ObterTarefasConcluidas()
        {
            return _tarefas.Where(t => t.Concluida).ToList();
        }

        /// <summary>
        /// Marca uma tarefa como concluída
        /// </summary>
        public void ConcluirTarefa(int id)
        {
            var tarefa = ObterTarefa(id);
            if (tarefa != null)
            {
                // Validar que a tarefa completou todos os pomodoros antes de concluir
                if (tarefa.PomodorosGastos < tarefa.PomodorosEstimados)
                {
                    throw new InvalidOperationException(
                        $"Não é possível concluir a tarefa '{tarefa.Titulo}'. " +
                        $"Ela ainda precisa completar {tarefa.PomodorosEstimados - tarefa.PomodorosGastos} pomodoro(s). " +
                        $"Pomodoros completados: {tarefa.PomodorosGastos}/{tarefa.PomodorosEstimados}");
                }
                
                tarefa.Concluir();
                SalvarTarefas();
            }
        }

        /// <summary>
        /// Estende os pomodoros estimados de uma tarefa
        /// </summary>
        public void EstenderPomodoros(int id, int pomodorosAdicionais)
        {
            var tarefa = ObterTarefa(id);
            if (tarefa != null)
            {
                tarefa.PomodorosEstimados += pomodorosAdicionais;
                SalvarTarefas();
            }
        }
    }
}

