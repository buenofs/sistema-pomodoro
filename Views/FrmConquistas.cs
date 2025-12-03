using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PomodoroGamificado.Controllers;
using PomodoroGamificado.Models;

namespace PomodoroGamificado.Views
{
    /// <summary>
    /// Formulário de conquistas
    /// </summary>
    public partial class FrmConquistas : Form
    {
        private ConquistaController _conquistaController;
        private UsuarioController _usuarioController;
        private TarefaController _tarefaController;

        private Label lblTitulo;
        private Label lblDesbloqueadas;
        private ListBox lstDesbloqueadas;
        private Label lblBloqueadas;
        private ListBox lstBloqueadas;
        private Label lblDescricao;
        private TextBox txtDescricao;
        private Button btnVoltar;
        private List<Conquista> _conquistasBloqueadas;

        public FrmConquistas(ConquistaController conquistaController, UsuarioController usuarioController, TarefaController tarefaController)
        {
            _conquistaController = conquistaController;
            _usuarioController = usuarioController;
            _tarefaController = tarefaController;
            InitializeComponent();
            CarregarConquistas();
        }

        private void InitializeComponent()
        {
            this.Text = "Conquistas";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitulo = new Label
            {
                Text = "Suas Conquistas",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(660, 30)
            };

            lblDesbloqueadas = new Label
            {
                Text = "Desbloqueadas:",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(20, 60),
                Size = new Size(320, 25)
            };

            lstDesbloqueadas = new ListBox
            {
                Location = new Point(20, 90),
                Size = new Size(320, 300),
                Font = new Font("Arial", 10)
            };

            lblBloqueadas = new Label
            {
                Text = "Bloqueadas:",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Location = new Point(360, 60),
                Size = new Size(320, 25)
            };

            lstBloqueadas = new ListBox
            {
                Location = new Point(360, 90),
                Size = new Size(320, 200),
                Font = new Font("Arial", 10)
            };
            lstBloqueadas.SelectedIndexChanged += LstBloqueadas_SelectedIndexChanged;

            lblDescricao = new Label
            {
                Text = "Descrição:",
                Font = new Font("Arial", 10, FontStyle.Bold),
                Location = new Point(360, 300),
                Size = new Size(320, 20)
            };

            txtDescricao = new TextBox
            {
                Location = new Point(360, 325),
                Size = new Size(320, 65),
                Font = new Font("Arial", 9),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnVoltar = new Button
            {
                Text = "Voltar",
                Location = new Point(580, 400),
                Size = new Size(100, 35)
            };
            btnVoltar.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblTitulo, lblDesbloqueadas, lstDesbloqueadas,
                lblBloqueadas, lstBloqueadas, lblDescricao, txtDescricao, btnVoltar
            });
        }

        private void CarregarConquistas()
        {
            lstDesbloqueadas.Items.Clear();
            lstBloqueadas.Items.Clear();
            txtDescricao.Text = "";

            var desbloqueadas = _conquistaController.ObterConquistasDesbloqueadas();
            _conquistasBloqueadas = _conquistaController.ObterConquistasBloqueadas();

            foreach (var conquista in desbloqueadas)
            {
                lstDesbloqueadas.Items.Add($"{conquista.Nome} - {conquista.Descricao}");
            }

            foreach (var conquista in _conquistasBloqueadas)
            {
                string progresso = "";
                if (_usuarioController.Usuario != null)
                {
                    var usuario = _usuarioController.Usuario;
                    progresso = $" ({usuario.TotalPomodoros}/{conquista.PomodorosNecessarios})";
                }
                lstBloqueadas.Items.Add($"[Bloqueada] {conquista.Nome}{progresso}");
            }

            lblDesbloqueadas.Text = $"Desbloqueadas: {desbloqueadas.Count}/{_conquistaController.Conquistas.Count}";
        }

        private void LstBloqueadas_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstBloqueadas.SelectedIndex >= 0 && lstBloqueadas.SelectedIndex < _conquistasBloqueadas.Count)
            {
                var conquista = _conquistasBloqueadas[lstBloqueadas.SelectedIndex];
                txtDescricao.Text = conquista.Descricao;
            }
            else
            {
                txtDescricao.Text = "";
            }
        }
    }
}

