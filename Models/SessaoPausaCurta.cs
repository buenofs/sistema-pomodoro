using PomodoroGamificado.Models.Enums;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa uma sessão de pausa curta
    /// </summary>
    public class SessaoPausaCurta : Sessao
    {
        public SessaoPausaCurta(int duracaoSegundos) 
            : base(duracaoSegundos, TipoSessao.PausaCurta)
        {
        }

        /// <summary>
        /// Finaliza a sessão de pausa curta
        /// </summary>
        public override void Finalizar()
        {
            DataFim = DateTime.Now;
            Completada = true;
        }

        /// <summary>
        /// Calcula os pontos ganhos (2 pontos por pausa respeitada)
        /// </summary>
        public override int CalcularPontos()
        {
            return Completada ? 2 : 0;
        }
    }
}

