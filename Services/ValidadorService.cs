using System.Collections.Generic;
using PomodoroGamificado.Models;

namespace PomodoroGamificado.Services
{
    /// <summary>
    /// Classe de resultado de validação
    /// </summary>
    public class ResultadoValidacao
    {
        public bool EstaValido { get; }
        public List<string> Erros { get; }

        public ResultadoValidacao(bool estaValido, List<string> erros)
        {
            EstaValido = estaValido;
            Erros = erros ?? new List<string>();
        }
    }

    /// <summary>
    /// Serviço para validação de dados
    /// </summary>
    public static class ValidadorService
    {
        /// <summary>
        /// Valida uma tarefa
        /// </summary>
        public static ResultadoValidacao ValidarTarefa(Tarefa tarefa)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(tarefa.Titulo))
                erros.Add("O título da tarefa é obrigatório.");

            if (tarefa.Titulo?.Length > 100)
                erros.Add("O título deve ter no máximo 100 caracteres.");

            if (tarefa.PomodorosEstimados < 1 || tarefa.PomodorosEstimados > 50)
                erros.Add("Informe entre 1 e 50 pomodoros estimados.");

            return new ResultadoValidacao(erros.Count == 0, erros);
        }

        /// <summary>
        /// Valida as configurações
        /// </summary>
        public static ResultadoValidacao ValidarConfiguracao(Configuracao configuracao)
        {
            var erros = new List<string>();

            // Validações em segundos para facilitar a demonstração
            if (configuracao.TempoTrabalho < 1 || configuracao.TempoTrabalho > 300)
                erros.Add("O tempo de trabalho deve estar entre 1 e 300 segundos.");

            if (configuracao.TempoPausaCurta < 1 || configuracao.TempoPausaCurta > 120)
                erros.Add("O tempo de pausa curta deve estar entre 1 e 120 segundos.");
            
            if (configuracao.TempoPausaLonga < 1 || configuracao.TempoPausaLonga > 300)
                erros.Add("O tempo de pausa longa deve estar entre 1 e 300 segundos.");

            return new ResultadoValidacao(erros.Count == 0, erros);
        }

        /// <summary>
        /// Valida o nome do usuário
        /// </summary>
        public static ResultadoValidacao ValidarNomeUsuario(string nome)
        {
            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(nome))
                erros.Add("O nome é obrigatório.");

            if (nome.Length < 2 || nome.Length > 50)
                erros.Add("O nome deve ter entre 2 e 50 caracteres.");

            return new ResultadoValidacao(erros.Count == 0, erros);
        }
    }
}

