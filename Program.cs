using System;
using System.Windows.Forms;
using PomodoroGamificado.Views;

namespace PomodoroGamificado
{
    /// <summary>
    /// Classe principal do programa
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal da aplicação
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmPrincipal());
        }
    }
}

