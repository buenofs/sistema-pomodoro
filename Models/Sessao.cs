using System;
using PomodoroGamificado.Models.Enums;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe abstrata base para representar uma sessão do Pomodoro
    /// </summary>
    public abstract class Sessao
    {
        private static int _proximoId = 1;
        
        public int Id { get; private set; }
        /// <summary>
        /// Duração da sessão em segundos
        /// </summary>
        public int DuracaoSegundos { get; protected set; }
        public DateTime DataInicio { get; protected set; }
        public DateTime? DataFim { get; protected set; }
        public bool Completada { get; protected set; }
        public TipoSessao Tipo { get; protected set; }

        protected Sessao(int duracaoSegundos, TipoSessao tipo)
        {
            Id = _proximoId++;
            DuracaoSegundos = duracaoSegundos;
            Tipo = tipo;
            Completada = false;
        }

        /// <summary>
        /// Inicia a sessão
        /// </summary>
        public virtual void Iniciar()
        {
            DataInicio = DateTime.Now;
        }

        /// <summary>
        /// Finaliza a sessão (método abstrato para polimorfismo)
        /// </summary>
        public abstract void Finalizar();

        /// <summary>
        /// Calcula os pontos ganhos pela sessão (método abstrato para polimorfismo)
        /// </summary>
        public abstract int CalcularPontos();
    }
}

