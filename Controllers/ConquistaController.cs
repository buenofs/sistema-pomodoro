using System.Collections.Generic;
using PomodoroGamificado.Models;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de conquistas
    /// </summary>
    public class ConquistaController
    {
        private List<Conquista> _conquistas;
        private const string CaminhoArquivoConquistas = "Data/conquistas.json";

        public List<Conquista> Conquistas => _conquistas;

        public ConquistaController()
        {
            CarregarConquistas();
        }

        /// <summary>
        /// Carrega as conquistas do arquivo ou cria as padrão
        /// </summary>
        private void CarregarConquistas()
        {
            _conquistas = JsonService.CarregarJson<List<Conquista>>(CaminhoArquivoConquistas);
            
            if (_conquistas == null || _conquistas.Count == 0)
            {
                _conquistas = CriarConquistasPadrao();
                SalvarConquistas();
            }
        }

        /// <summary>
        /// Cria a lista de conquistas padrão do sistema
        /// </summary>
        private List<Conquista> CriarConquistasPadrao()
        {
            return new List<Conquista>
            {
                new Conquista("primeiro_pomodoro", "Primeiro Passo", 
                    "Complete seu primeiro pomodoro", 1, 50),
                new Conquista("cinco_pomodoros", "Iniciante", 
                    "Complete 5 pomodoros", 5, 80),
                new Conquista("dez_pomodoros", "Produtivo", 
                    "Complete 10 pomodoros", 10, 100),
                new Conquista("vinte_pomodoros", "Dedicado", 
                    "Complete 20 pomodoros", 20, 150),
                new Conquista("cinquenta_pomodoros", "Focado", 
                    "Complete 50 pomodoros", 50, 300),
                new Conquista("cem_pomodoros", "Centurião", 
                    "Complete 100 pomodoros", 100, 500)
            };
        }

        /// <summary>
        /// Salva as conquistas no arquivo
        /// </summary>
        private void SalvarConquistas()
        {
            JsonService.SalvarJson(_conquistas, CaminhoArquivoConquistas);
        }

        /// <summary>
        /// Verifica e desbloqueia conquistas baseado no total de pomodoros do usuário
        /// </summary>
        public List<Conquista> VerificarConquistas(Usuario usuario)
        {
            List<Conquista> novasConquistas = new List<Conquista>();

            foreach (Conquista conquista in _conquistas)
            {
                if (conquista.VerificarDesbloqueio(usuario.TotalPomodoros))
                {
                    conquista.Desbloquear();
                    usuario.AdicionarConquista(conquista.Id);
                    usuario.AdicionarPontos(conquista.PontosBonus);
                    novasConquistas.Add(conquista);
                }
            }

            if (novasConquistas.Count > 0)
            {
                SalvarConquistas();
            }

            return novasConquistas;
        }

        /// <summary>
        /// Obtém conquistas desbloqueadas
        /// </summary>
        public List<Conquista> ObterConquistasDesbloqueadas()
        {
            List<Conquista> resultado = new List<Conquista>();
            foreach (Conquista conquista in _conquistas)
            {
                if (conquista.Desbloqueada)
                {
                    resultado.Add(conquista);
                }
            }
            return resultado;
        }

        /// <summary>
        /// Obtém conquistas bloqueadas
        /// </summary>
        public List<Conquista> ObterConquistasBloqueadas()
        {
            List<Conquista> resultado = new List<Conquista>();
            foreach (Conquista conquista in _conquistas)
            {
                if (!conquista.Desbloqueada)
                {
                    resultado.Add(conquista);
                }
            }
            return resultado;
        }

        /// <summary>
        /// Obtém uma conquista por ID
        /// </summary>
        public Conquista? ObterConquista(string id)
        {
            foreach (Conquista conquista in _conquistas)
            {
                if (conquista.Id == id)
                {
                    return conquista;
                }
            }
            return null;
        }
    }
}

