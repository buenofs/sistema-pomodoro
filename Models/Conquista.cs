using System;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa uma conquista/achievement do sistema
    /// Conquistas são desbloqueadas ao completar certo número de pomodoros
    /// </summary>
    public class Conquista
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int PomodorosNecessarios { get; set; }
        public int PontosBonus { get; set; }
        public bool Desbloqueada { get; set; }
        public DateTime? DataDesbloqueio { get; set; }

        public Conquista(string id, string nome, string descricao, int pomodorosNecessarios, int pontosBonus = 0)
        {
            Id = id;
            Nome = nome;
            Descricao = descricao;
            PomodorosNecessarios = pomodorosNecessarios;
            PontosBonus = pontosBonus;
            Desbloqueada = false;
        }

        /// <summary>
        /// Desbloqueia a conquista
        /// </summary>
        public void Desbloquear()
        {
            if (!Desbloqueada)
            {
                Desbloqueada = true;
                DataDesbloqueio = DateTime.Now;
            }
        }

        /// <summary>
        /// Verifica se o critério da conquista foi atendido
        /// </summary>
        public bool VerificarDesbloqueio(int totalPomodoros)
        {
            if (Desbloqueada)
            {
                return false;
            }

            return totalPomodoros >= PomodorosNecessarios;
        }
    }
}

