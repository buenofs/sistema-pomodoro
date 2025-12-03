using System;
using PomodoroGamificado.Models;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento do usuário
    /// </summary>
    public class UsuarioController
    {
        private Usuario? _usuario;
        private const string CaminhoArquivoUsuario = "Data/usuario.json";

        public Usuario? Usuario => _usuario;

        /// <summary>
        /// Carrega o usuário do arquivo ou cria um novo
        /// </summary>
        public Usuario CarregarOuCriarUsuario(string nome)
        {
            var resultado = ValidadorService.ValidarNomeUsuario(nome);
            if (!resultado.EstaValido)
            {
                throw new ArgumentException(string.Join("\n", resultado.Erros));
            }

            _usuario = JsonService.CarregarJson<Usuario>(CaminhoArquivoUsuario);

            if (_usuario == null)
            {
                _usuario = new Usuario(nome);
                SalvarUsuario();
            }

            return _usuario;
        }

        /// <summary>
        /// Salva o usuário no arquivo
        /// </summary>
        public void SalvarUsuario()
        {
            if (_usuario != null)
            {
                JsonService.SalvarJson(_usuario, CaminhoArquivoUsuario);
            }
        }

        /// <summary>
        /// Adiciona pontos ao usuário
        /// </summary>
        public void AdicionarPontos(int pontos)
        {
            if (_usuario != null)
            {
                _usuario.AdicionarPontos(pontos);
                SalvarUsuario();
            }
        }

        /// <summary>
        /// Incrementa pomodoros do usuário
        /// </summary>
        public void IncrementarPomodoros(int minutos)
        {
            if (_usuario != null)
            {
                _usuario.IncrementarPomodoros(minutos);
                SalvarUsuario();
            }
        }

        /// <summary>
        /// Adiciona uma conquista ao usuário
        /// </summary>
        public void AdicionarConquista(string idConquista)
        {
            if (_usuario != null)
            {
                _usuario.AdicionarConquista(idConquista);
                SalvarUsuario();
            }
        }
    }
}

