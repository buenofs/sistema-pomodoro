namespace PomodoroGamificado.Patterns.Observer
{
    /// <summary>
    /// Interface do padrão Observer para notificações de eventos
    /// </summary>
    public interface IObservador
    {
        /// <summary>
        /// Notifica o observador sobre um evento ocorrido
        /// </summary>
        /// <param name="evento">Nome do evento</param>
        /// <param name="dados">Dados relacionados ao evento</param>
        void Notificar(string evento, object? dados);
    }
}

