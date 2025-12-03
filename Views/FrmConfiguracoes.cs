using System;
using System.Drawing;
using System.Windows.Forms;
using PomodoroGamificado.Models;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Views
{
    /// <summary>
    /// Formulário de configurações (simplificado)
    /// </summary>
    public partial class FrmConfiguracoes : Form
    {
        private Configuracao _config;

        private NumericUpDown numTrabalho;
        private NumericUpDown numPausaCurta;
        private NumericUpDown numPausaLonga;
        private Button btnSalvar;
        private Button btnCancelar;
        private Label lblErro;

        public FrmConfiguracoes()
        {
            _config = Configuracao.ObterInstancia();
            InitializeComponent();
            CarregarConfiguracoes();
        }

        private void InitializeComponent()
        {
            this.Text = "Configuracoes";
            this.Size = new Size(420, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var lblTrabalho = new Label
            {
                Text = "Tempo de Trabalho (segundos):",
                Location = new Point(20, 20),
                Size = new Size(200, 20)
            };

            numTrabalho = new NumericUpDown
            {
                Location = new Point(20, 45),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 300,
                Value = 25
            };

            var lblPausaCurta = new Label
            {
                Text = "Pausa Curta (segundos):",
                Location = new Point(20, 85),
                Size = new Size(200, 20)
            };

            numPausaCurta = new NumericUpDown
            {
                Location = new Point(20, 110),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 120,
                Value = 5
            };

            var lblPausaLonga = new Label
            {
                Text = "Pausa Longa (segundos):",
                Location = new Point(20, 150),
                Size = new Size(200, 20)
            };

            numPausaLonga = new NumericUpDown
            {
                Location = new Point(20, 175),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 300,
                Value = 15
            };

            lblErro = new Label
            {
                Text = "",
                Location = new Point(20, 210),
                Size = new Size(350, 30),
                ForeColor = Color.Red,
                Visible = false
            };

            btnSalvar = new Button
            {
                Text = "Salvar",
                Location = new Point(200, 250),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSalvar.Click += BtnSalvar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(310, 250),
                Size = new Size(80, 35)
            };
            btnCancelar.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                lblTrabalho, numTrabalho, lblPausaCurta, numPausaCurta,
                lblPausaLonga, numPausaLonga, lblErro, btnSalvar, btnCancelar
            });
        }

        private void CarregarConfiguracoes()
        {
            numTrabalho.Value = _config.TempoTrabalho;
            numPausaCurta.Value = _config.TempoPausaCurta;
            numPausaLonga.Value = _config.TempoPausaLonga;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            lblErro.Visible = false;
            lblErro.Text = "";

            try
            {
                _config.TempoTrabalho = (int)numTrabalho.Value;
                _config.TempoPausaCurta = (int)numPausaCurta.Value;
                _config.TempoPausaLonga = (int)numPausaLonga.Value;

                _config.Salvar();
                MessageBox.Show("Configurações salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception excecao)
            {
                lblErro.Text = $"Erro ao salvar: {excecao.Message}";
                lblErro.Visible = true;
            }
        }
    }
}
