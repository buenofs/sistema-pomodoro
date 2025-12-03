using System;
using System.IO;
using System.Text.Json;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe Singleton para gerenciar as configurações do sistema
    /// </summary>
    public class Configuracao
    {
        private static Configuracao? _instancia;
        private const string ArquivoConfiguracao = "Data/configuracoes.json";

        // Propriedades de configuração
        // NOTA: Os tempos são armazenados em SEGUNDOS (não minutos) para facilitar demonstração
        public int TempoTrabalho { get; set; } = 25;
        public int TempoPausaCurta { get; set; } = 5;
        public int TempoPausaLonga { get; set; } = 15;

        // Construtor privado - impede criação direta da classe
        private Configuracao()
        {
            Carregar();
        }

        /// <summary>
        /// Obtém a instância única do Singleton
        /// Garante que apenas uma instância da classe existe
        /// </summary>
        public static Configuracao ObterInstancia()
        {
            // Se ainda não existe uma instância, cria uma nova
            if (_instancia == null)
            {
                _instancia = new Configuracao();
            }
            return _instancia;
        }

        /// <summary>
        /// Salva as configurações em arquivo JSON
        /// </summary>
        public void Salvar()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ArquivoConfiguracao) ?? "Data");
                var opcoes = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(this, opcoes);
                File.WriteAllText(ArquivoConfiguracao, json);
            }
            catch (Exception excecao)
            {
                throw new Exception($"Erro ao salvar configurações: {excecao.Message}", excecao);
            }
        }

        /// <summary>
        /// Carrega as configurações do arquivo JSON
        /// </summary>
        public void Carregar()
        {
            try
            {
                if (File.Exists(ArquivoConfiguracao))
                {
                    string json = File.ReadAllText(ArquivoConfiguracao);
                    var opcoes = new JsonSerializerOptions 
                    { 
                        PropertyNameCaseInsensitive = true 
                    };
                    
                    // Usar JsonDocument para evitar recursão infinita
                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        JsonElement root = doc.RootElement;
                        
                        if (root.TryGetProperty("TempoTrabalho", out JsonElement tempoTrabalho))
                        {
                            TempoTrabalho = tempoTrabalho.GetInt32();
                        }
                        
                        if (root.TryGetProperty("TempoPausaCurta", out JsonElement tempoPausaCurta))
                        {
                            TempoPausaCurta = tempoPausaCurta.GetInt32();
                        }
                        
                        if (root.TryGetProperty("TempoPausaLonga", out JsonElement tempoPausaLonga))
                        {
                            TempoPausaLonga = tempoPausaLonga.GetInt32();
                        }
                    }
                }
            }
            catch (Exception excecao)
            {
                // Se houver erro, mantém os valores padrão
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar configurações: {excecao.Message}");
            }
        }
    }
}

