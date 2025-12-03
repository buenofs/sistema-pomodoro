using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PomodoroGamificado.Services
{
    /// <summary>
    /// Serviço para serialização e deserialização JSON
    /// </summary>
    public static class JsonService
    {
        private static readonly JsonSerializerOptions _opcoes = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        /// <summary>
        /// Serializa um objeto para JSON e salva em arquivo
        /// </summary>
        public static void SalvarJson<T>(T objeto, string caminhoArquivo)
        {
            try
            {
                string? diretorio = Path.GetDirectoryName(caminhoArquivo);
                if (diretorio == null)
                {
                    diretorio = "Data";
                }
                Directory.CreateDirectory(diretorio);
                string json = JsonSerializer.Serialize(objeto, _opcoes);
                File.WriteAllText(caminhoArquivo, json);
            }
            catch (Exception excecao)
            {
                throw new Exception("Erro ao salvar JSON: " + excecao.Message, excecao);
            }
        }

        /// <summary>
        /// Carrega um objeto de um arquivo JSON
        /// </summary>
        public static T? CarregarJson<T>(string caminhoArquivo)
        {
            try
            {
                if (File.Exists(caminhoArquivo))
                {
                    string json = File.ReadAllText(caminhoArquivo);
                    return JsonSerializer.Deserialize<T>(json, _opcoes);
                }
                return default(T);
            }
            catch (Exception excecao)
            {
                throw new Exception("Erro ao carregar JSON: " + excecao.Message, excecao);
            }
        }
    }
}

