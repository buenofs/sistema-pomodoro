using System;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa uma tarefa do usuário
    /// </summary>
    public class Tarefa
    {
        private static int _proximoId = 1;
        
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public bool Concluida { get; set; }
        public int PomodorosEstimados { get; set; }
        public int PomodorosGastos { get; set; }

        // Construtor padrão para serialização JSON
        public Tarefa()
        {
            Id = _proximoId++;
            Titulo = "";
            PomodorosEstimados = 1;
            DataCriacao = DateTime.Now;
            Concluida = false;
            PomodorosGastos = 0;
        }

        public Tarefa(string titulo, int pomodorosEstimados) : this()
        {
            Titulo = titulo;
            PomodorosEstimados = pomodorosEstimados;
        }

        /// <summary>
        /// Adiciona um pomodoro gasto na tarefa
        /// </summary>
        public void AdicionarPomodoro()
        {
            PomodorosGastos++;
        }

        /// <summary>
        /// Marca a tarefa como concluída
        /// </summary>
        public void Concluir()
        {
            Concluida = true;
            DataConclusao = DateTime.Now;
        }
    }
}

