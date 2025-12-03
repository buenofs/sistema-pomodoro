using System;
using System.IO;

namespace PomodoroGamificado.Services
{
    /// <summary>
    /// Serviço para operações de arquivo
    /// </summary>
    public static class ArquivoService
    {
        /// <summary>
        /// Escreve uma linha no arquivo de histórico
        /// </summary>
        public static void EscreverHistorico(string linha)
        {
            try
            {
                string caminho = "Data/historico_sessoes.txt";
                Directory.CreateDirectory(Path.GetDirectoryName(caminho) ?? "Data");
                
                if (!File.Exists(caminho))
                {
                    File.WriteAllText(caminho, "================================================================================\n" +
                                               "                        HISTÓRICO DE SESSÕES POMODORO\n" +
                                               "================================================================================\n\n");
                }

                File.AppendAllText(caminho, linha + Environment.NewLine);
            }
            catch (Exception excecao)
            {
                throw new Exception($"Erro ao escrever histórico: {excecao.Message}", excecao);
            }
        }

        /// <summary>
        /// Lê o conteúdo completo do arquivo de histórico
        /// </summary>
        public static string LerHistorico()
        {
            try
            {
                string caminho = "Data/historico_sessoes.txt";
                if (File.Exists(caminho))
                {
                    return File.ReadAllText(caminho);
                }
                return string.Empty;
            }
            catch (Exception excecao)
            {
                throw new Exception($"Erro ao ler histórico: {excecao.Message}", excecao);
            }
        }
    }
}

