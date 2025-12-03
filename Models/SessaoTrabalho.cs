using System;
using PomodoroGamificado.Models.Enums;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa uma sessão de trabalho (Pomodoro)
    /// </summary>
    public class SessaoTrabalho : Sessao
    {
        public Tarefa? Tarefa { get; set; }

        public SessaoTrabalho(int duracaoSegundos) 
            : base(duracaoSegundos, TipoSessao.Trabalho)
        {
        }

        /// <summary>
        /// Finaliza a sessão de trabalho
        /// </summary>
        public override void Finalizar()
        {
            DataFim = DateTime.Now;
            Completada = true;

            if (Tarefa != null)
            {
                Tarefa.AdicionarPomodoro();
            }
        }

        /// <summary>
        /// Calcula os pontos ganhos (10 pontos por pomodoro completo)
        /// </summary>
        public override int CalcularPontos()
        {
            return Completada ? 10 : 0;
        }
    }
}

