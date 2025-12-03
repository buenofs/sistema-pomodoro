using PomodoroGamificado.Models.Enums;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa uma sessão de pausa longa
    /// </summary>
    public class SessaoPausaLonga : Sessao
    {
        public SessaoPausaLonga(int duracaoSegundos) 
            : base(duracaoSegundos, TipoSessao.PausaLonga)
        {
        }

        /// <summary>
        /// Finaliza a sessão de pausa longa
        /// </summary>
        public override void Finalizar()
        {
            DataFim = DateTime.Now;
            Completada = true;
        }

        /// <summary>
        /// Calcula os pontos ganhos (5 pontos por pausa longa respeitada)
        /// </summary>
        public override int CalcularPontos()
        {
            return Completada ? 5 : 0;
        }
    }
}

