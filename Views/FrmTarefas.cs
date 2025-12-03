using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PomodoroGamificado.Controllers;
using PomodoroGamificado.Models;

namespace PomodoroGamificado.Views
{
    /// <summary>
    /// Formulário de gerenciamento de tarefas
    /// </summary>
    public partial class FrmTarefas : Form
    {
        private TarefaController _controller;
        private ListBox lstTarefas;
        private Button btnNovaTarefa;
        private Button btnEditar;
        private Button btnExcluir;
        private Button btnVoltar;
        private Label lblTitulo;

        public FrmTarefas(TarefaController controller)
        {
            _controller = controller;
            InitializeComponent();
            CarregarTarefas();
        }

        private void InitializeComponent()
        {
            this.Text = "Gerenciador de Tarefas";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitulo = new Label
            {
                Text = "Minhas Tarefas",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(660, 30)
            };

            lstTarefas = new ListBox
            {
                Location = new Point(20, 60),
                Size = new Size(660, 320),
                Font = new Font("Arial", 10)
            };
            lstTarefas.SelectedIndexChanged += LstTarefas_SelectedIndexChanged;

            btnNovaTarefa = new Button
            {
                Text = "+ Nova Tarefa",
                Location = new Point(20, 390),
                Size = new Size(120, 35),
                Font = new Font("Arial", 9),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnNovaTarefa.Click += BtnNovaTarefa_Click;

            btnEditar = new Button
            {
                Text = "Editar",
                Location = new Point(150, 390),
                Size = new Size(120, 35),
                Font = new Font("Arial", 9),
                Enabled = false
            };
            btnEditar.Click += BtnEditar_Click;

            btnExcluir = new Button
            {
                Text = "Excluir",
                Location = new Point(280, 390),
                Size = new Size(120, 35),
                Font = new Font("Arial", 9),
                Enabled = false,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExcluir.Click += BtnExcluir_Click;

            btnVoltar = new Button
            {
                Text = "Voltar",
                Location = new Point(410, 390),
                Size = new Size(120, 35),
                Font = new Font("Arial", 9)
            };
            btnVoltar.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

            this.Controls.AddRange(new Control[]
            {
                lblTitulo, lstTarefas, btnNovaTarefa, btnEditar,
                btnExcluir, btnVoltar
            });
        }

        private void CarregarTarefas()
        {
            lstTarefas.Items.Clear();
            foreach (var tarefa in _controller.Tarefas)
            {
                string status = tarefa.Concluida ? "[Concluida]" : "[Pendente]";
                string pomodoros = $"Pomodoros: {tarefa.PomodorosGastos}/{tarefa.PomodorosEstimados}";
                string progresso = tarefa.PomodorosGastos >= tarefa.PomodorosEstimados ? " ✓" : "";
                lstTarefas.Items.Add($"{status} {tarefa.Titulo} - {pomodoros}{progresso}");
            }
            
            // Atualizar estado dos botões após recarregar
            LstTarefas_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private void LstTarefas_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool selecionado = lstTarefas.SelectedIndex >= 0;
            btnEditar.Enabled = selecionado;
            btnExcluir.Enabled = selecionado;
        }

        private void BtnNovaTarefa_Click(object? sender, EventArgs e)
        {
            var frmNovaTarefa = new FrmNovaTarefa(_controller);
            if (frmNovaTarefa.ShowDialog() == DialogResult.OK)
            {
                CarregarTarefas();
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (lstTarefas.SelectedIndex >= 0)
            {
                var tarefa = _controller.Tarefas[lstTarefas.SelectedIndex];
                var frmNovaTarefa = new FrmNovaTarefa(_controller, tarefa);
                if (frmNovaTarefa.ShowDialog() == DialogResult.OK)
                {
                    CarregarTarefas();
                }
            }
        }


        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (lstTarefas.SelectedIndex >= 0)
            {
                var tarefa = _controller.Tarefas[lstTarefas.SelectedIndex];
                if (MessageBox.Show($"Deseja realmente excluir a tarefa '{tarefa.Titulo}'?", 
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _controller.RemoverTarefa(tarefa.Id);
                    CarregarTarefas();
                }
            }
        }
    }
}

