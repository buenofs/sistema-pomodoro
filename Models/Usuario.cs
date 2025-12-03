using System;
using System.Collections.Generic;

namespace PomodoroGamificado.Models
{
    /// <summary>
    /// Classe que representa o usuário do sistema
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataCadastro { get; set; }
        public int PontosTotais { get; set; }
        public int TotalPomodoros { get; set; }
        public int TempoTotalFocoMinutos { get; set; }
        public List<string> Conquistas { get; set; }
        
        /// <summary>
        /// Calcula o nível atual baseado nos pontos (a cada 100 pontos = 1 nível)
        /// </summary>
        public int Nivel => (PontosTotais / 100) + 1;

        // Construtor padrão para serialização JSON
        public Usuario()
        {
            Id = 0;
            Nome = "";
            DataCadastro = DateTime.Now;
            PontosTotais = 0;
            TotalPomodoros = 0;
            TempoTotalFocoMinutos = 0;
            Conquistas = new List<string>();
        }

        public Usuario(string nome) : this()
        {
            Nome = nome;
        }

        /// <summary>
        /// Adiciona pontos ao usuário
        /// </summary>
        public void AdicionarPontos(int pontos)
        {
            PontosTotais += pontos;
        }

        /// <summary>
        /// Adiciona uma conquista desbloqueada
        /// </summary>
        public void AdicionarConquista(string idConquista)
        {
            if (!Conquistas.Contains(idConquista))
            {
                Conquistas.Add(idConquista);
            }
        }

        /// <summary>
        /// Incrementa o total de pomodoros completados
        /// </summary>
        public void IncrementarPomodoros(int minutos)
        {
            TotalPomodoros++;
            TempoTotalFocoMinutos += minutos;
        }
    }
}

