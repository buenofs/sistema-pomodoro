using System;
using System.Drawing;
using System.Windows.Forms;
using PomodoroGamificado.Controllers;
using PomodoroGamificado.Models;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Views
{
    /// <summary>
    /// Formulário para criar/editar tarefas
    /// </summary>
    public partial class FrmNovaTarefa : Form
    {
        private TarefaController _controller;
        private Tarefa? _tarefaEditando;

        private TextBox txtTitulo;
        private TextBox txtDescricao;
        private NumericUpDown numPomodoros;
        private Button btnSalvar;
        private Button btnCancelar;
        private Label lblErro;

        public FrmNovaTarefa(TarefaController controller, Tarefa? tarefa = null)
        {
            _controller = controller;
            _tarefaEditando = tarefa;
            InitializeComponent();
            
            if (tarefa != null)
            {
                PreencherDados(tarefa);
            }
        }

        private void InitializeComponent()
        {
            this.Text = _tarefaEditando == null ? "Nova Tarefa" : "Editar Tarefa";
            this.Size = new Size(500, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTituloLabel = new Label
            {
                Text = "Título:",
                Location = new Point(20, 20),
                Size = new Size(100, 20)
            };

            txtTitulo = new TextBox
            {
                Location = new Point(20, 45),
                Size = new Size(440, 25)
            };

            var lblDescricaoLabel = new Label
            {
                Text = "Descrição:",
                Location = new Point(20, 80),
                Size = new Size(100, 20)
            };

            txtDescricao = new TextBox
            {
                Location = new Point(20, 105),
                Size = new Size(440, 80),
                Multiline = true
            };

            var lblPomodorosLabel = new Label
            {
                Text = "Pomodoros Estimados:",
                Location = new Point(20, 200),
                Size = new Size(150, 20)
            };

            numPomodoros = new NumericUpDown
            {
                Location = new Point(20, 225),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 50,
                Value = 1
            };

            lblErro = new Label
            {
                Text = "",
                Location = new Point(20, 260),
                Size = new Size(440, 30),
                ForeColor = Color.Red,
                Visible = false
            };

            btnSalvar = new Button
            {
                Text = "Salvar",
                Location = new Point(280, 220),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSalvar.Click += BtnSalvar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(390, 220),
                Size = new Size(100, 35)
            };
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                lblTituloLabel, txtTitulo, lblDescricaoLabel, txtDescricao,
                lblPomodorosLabel, numPomodoros, lblErro, btnSalvar, btnCancelar
            });
        }

        private void PreencherDados(Tarefa tarefa)
        {
            txtTitulo.Text = tarefa.Titulo;
            txtDescricao.Text = tarefa.Descricao ?? "";
            numPomodoros.Value = tarefa.PomodorosEstimados;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            lblErro.Visible = false;
            lblErro.Text = "";

            try
            {
                if (_tarefaEditando == null)
                {
                    // Criar nova tarefa
                    _controller.CriarTarefa(
                        txtTitulo.Text,
                        (int)numPomodoros.Value,
                        string.IsNullOrWhiteSpace(txtDescricao.Text) ? null : txtDescricao.Text
                    );
                }
                else
                {
                    // Editar tarefa existente
                    _tarefaEditando.Titulo = txtTitulo.Text;
                    _tarefaEditando.Descricao = string.IsNullOrWhiteSpace(txtDescricao.Text) ? null : txtDescricao.Text;
                    _tarefaEditando.PomodorosEstimados = (int)numPomodoros.Value;
                    
                    _controller.AtualizarTarefa(_tarefaEditando);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException excecao)
            {
                lblErro.Text = excecao.Message;
                lblErro.Visible = true;
            }
            catch (Exception excecao)
            {
                lblErro.Text = $"Erro: {excecao.Message}";
                lblErro.Visible = true;
            }
        }
    }
}

