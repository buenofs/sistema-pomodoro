using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PomodoroGamificado.Controllers;
using PomodoroGamificado.Models;
using PomodoroGamificado.Models.Enums;
using PomodoroGamificado.Patterns.Observer;
using PomodoroGamificado.Services;

namespace PomodoroGamificado.Views
{
    /// <summary>
    /// Classe auxiliar para itens do ComboBox
    /// </summary>
    public class TarefaComboBoxItem
    {
        public string Text { get; set; }
        public Tarefa? Tarefa { get; set; }

        public TarefaComboBoxItem(string text, Tarefa? tarefa = null)
        {
            Text = text;
            Tarefa = tarefa;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    /// <summary>
    /// Formulário principal do sistema - Timer Pomodoro
    /// </summary>
    public partial class FrmPrincipal : Form, IObservador
    {
        private TimerController _timerController;
        private UsuarioController _usuarioController;
        private ConquistaController _conquistaController;
        private TarefaController _tarefaController;

        private Label lblTitulo;
        private Label lblTempo;
        private ProgressBar progressBar;
        private TextBox txtNovaTarefaRapida;
        private Button btnCriarTarefaRapida;
        private Label lblTarefaAtual;
        private ComboBox cmbTarefas;
        private Label lblTipoSessao;
        private ComboBox cmbTipoSessao;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnCancelar;
        private Label lblStatus;
        private Panel pnlStats;
        private Label lblPomodorosHoje;
        private Label lblStreak;
        private Label lblNivel;
        private Label lblPontos;
        private Button btnTarefas;
        private Button btnConquistas;
        private Button btnConfiguracoes;

        // Cores do tema
        private readonly Color CorPrincipal = Color.FromArgb(231, 76, 60); // Vermelho Pomodoro
        private readonly Color CorSecundaria = Color.FromArgb(52, 73, 94); // Azul escuro
        private readonly Color CorSucesso = Color.FromArgb(46, 204, 113); // Verde
        private readonly Color CorAviso = Color.FromArgb(241, 196, 15); // Amarelo
        private readonly Color CorFundo = Color.FromArgb(245, 246, 250); // Cinza claro
        private readonly Color CorTexto = Color.FromArgb(44, 62, 80); // Azul escuro texto

        public FrmPrincipal()
        {
            InitializeComponent();
            InicializarControllers();
            ConfigurarInterface();
            AtualizarDisplay();
            CarregarTarefas();
        }

        private void InitializeComponent()
        {
            this.Text = "Pomodoro Gamificado";
            this.Size = new Size(750, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = CorFundo;
            
            try
            {
                this.Icon = new Icon(Path.Combine(Application.StartupPath, "Resources", "Images", "icon-32.ico"));
            }
            catch { /* Ignora se não encontrar o ícone */ }

            // Painel superior com título
            var pnlHeader = new Panel
            {
                BackColor = CorPrincipal,
                Location = new Point(0, 0),
                Size = new Size(750, 70),
                Dock = DockStyle.Top
            };

            lblTitulo = new Label
            {
                Text = "Sessao de Trabalho",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };
            pnlHeader.Controls.Add(lblTitulo);

            // Display de tempo (inicializado com 25 segundos = 00:25)
            lblTempo = new Label
            {
                Text = "00:25",
                Font = new Font("Segoe UI", 64, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 80),
                Size = new Size(750, 110),
                ForeColor = CorPrincipal,
                BackColor = Color.White
            };

            // Barra de progresso
            progressBar = new ProgressBar
            {
                Location = new Point(75, 200),
                Size = new Size(600, 30),
                Style = ProgressBarStyle.Continuous,
                ForeColor = CorPrincipal
            };

            // Campo para criar tarefa rápida
            var lblNovaTarefa = new Label
            {
                Text = "Criar tarefa rapida:",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(75, 245),
                Size = new Size(150, 20)
            };

            txtNovaTarefaRapida = new TextBox
            {
                Location = new Point(75, 270),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 10)
            };
            txtNovaTarefaRapida.KeyDown += TxtNovaTarefaRapida_KeyDown;
            txtNovaTarefaRapida.Enter += (s, e) => 
            { 
                if (txtNovaTarefaRapida.Text == "Digite o nome da tarefa...")
                {
                    txtNovaTarefaRapida.Text = "";
                    txtNovaTarefaRapida.ForeColor = CorTexto;
                }
            };
            txtNovaTarefaRapida.Leave += (s, e) => 
            { 
                if (string.IsNullOrWhiteSpace(txtNovaTarefaRapida.Text))
                {
                    txtNovaTarefaRapida.Text = "Digite o nome da tarefa...";
                    txtNovaTarefaRapida.ForeColor = Color.Gray;
                }
            };
            txtNovaTarefaRapida.Text = "Digite o nome da tarefa...";
            txtNovaTarefaRapida.ForeColor = Color.Gray;

            btnCriarTarefaRapida = new Button
            {
                Text = "+",
                Location = new Point(580, 270),
                Size = new Size(50, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = CorSucesso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCriarTarefaRapida.FlatAppearance.BorderSize = 0;
            btnCriarTarefaRapida.Click += BtnCriarTarefaRapida_Click;

            // Label para seleção de tipo de sessão
            lblTipoSessao = new Label
            {
                Text = "Tipo de sessao:",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(75, 310),
                Size = new Size(150, 20)
            };

            // ComboBox para selecionar tipo de sessão
            cmbTipoSessao = new ComboBox
            {
                Location = new Point(75, 335),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoSessao.Items.Add("Trabalho");
            cmbTipoSessao.Items.Add("Pausa Curta");
            cmbTipoSessao.Items.Add("Pausa Longa");
            cmbTipoSessao.SelectedIndex = 0; // Padrão: Trabalho
            cmbTipoSessao.SelectedIndexChanged += CmbTipoSessao_SelectedIndexChanged;

            // Label para seleção de tarefa
            var lblSelecionarTarefa = new Label
            {
                Text = "Ou selecione uma tarefa existente:",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(375, 310),
                Size = new Size(250, 20)
            };

            // ComboBox para selecionar tarefas
            cmbTarefas = new ComboBox
            {
                Location = new Point(375, 335),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTarefas.SelectedIndexChanged += CmbTarefas_SelectedIndexChanged;

            // Tarefa atual
            lblTarefaAtual = new Label
            {
                Text = "Tarefa Atual: Nenhuma",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(75, 370),
                Size = new Size(600, 25)
            };

            // Botões de controle
            btnIniciar = new Button
            {
                Text = "INICIAR",
                Location = new Point(200, 410),
                Size = new Size(110, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = CorSucesso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.Click += BtnIniciar_Click;

            btnPausar = new Button
            {
                Text = "PAUSAR",
                Location = new Point(320, 410),
                Size = new Size(110, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = CorAviso,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnPausar.FlatAppearance.BorderSize = 0;
            btnPausar.Click += BtnPausar_Click;

            btnCancelar = new Button
            {
                Text = "CANCELAR",
                Location = new Point(440, 410),
                Size = new Size(110, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = CorPrincipal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += BtnCancelar_Click;

            // Status
            lblStatus = new Label
            {
                Text = "Pronto para começar",
                Font = new Font("Segoe UI", 10),
                ForeColor = CorTexto,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(75, 465),
                Size = new Size(600, 25)
            };

            // Painel de estatísticas
            pnlStats = new Panel
            {
                BackColor = Color.White,
                Location = new Point(75, 500),
                Size = new Size(600, 80),
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPomodorosHoje = new Label
            {
                Text = "Hoje: 0/8",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(15, 10),
                Size = new Size(140, 20)
            };

            lblStreak = new Label
            {
                Text = "Sequencia: 0 dias",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(15, 35),
                Size = new Size(140, 20)
            };

            lblNivel = new Label
            {
                Text = "Nivel: 1",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(170, 10),
                Size = new Size(140, 20)
            };

            lblPontos = new Label
            {
                Text = "Pontos: 0",
                Font = new Font("Segoe UI", 9),
                ForeColor = CorTexto,
                Location = new Point(170, 35),
                Size = new Size(140, 20)
            };

            pnlStats.Controls.AddRange(new Control[] { lblPomodorosHoje, lblStreak, lblNivel, lblPontos });

            // Botões de navegação (centralizados)
            btnTarefas = new Button
            {
                Text = "Tarefas",
                Location = new Point(95, 595),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 9),
                BackColor = CorSecundaria,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTarefas.FlatAppearance.BorderSize = 0;
            btnTarefas.Click += BtnTarefas_Click;

            btnConquistas = new Button
            {
                Text = "Conquistas",
                Location = new Point(305, 595),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 9),
                BackColor = CorSecundaria,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConquistas.FlatAppearance.BorderSize = 0;
            btnConquistas.Click += BtnConquistas_Click;

            btnConfiguracoes = new Button
            {
                Text = "Configuracoes",
                Location = new Point(515, 595),
                Size = new Size(140, 35),
                Font = new Font("Segoe UI", 9),
                BackColor = CorSecundaria,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConfiguracoes.FlatAppearance.BorderSize = 0;
            btnConfiguracoes.Click += BtnConfiguracoes_Click;

            // Adicionar controles ao formulário
            this.Controls.Add(pnlHeader);
            this.Controls.AddRange(new Control[]
            {
                lblTempo, progressBar, lblNovaTarefa, txtNovaTarefaRapida, btnCriarTarefaRapida,
                lblTipoSessao, cmbTipoSessao, lblSelecionarTarefa, cmbTarefas, lblTarefaAtual,
                btnIniciar, btnPausar, btnCancelar, lblStatus, pnlStats,
                btnTarefas, btnConquistas, btnConfiguracoes
            });
        }

        private void InicializarControllers()
        {
            _timerController = new TimerController();
            _usuarioController = new UsuarioController();
            _conquistaController = new ConquistaController();
            _tarefaController = new TarefaController();

            // Registrar como observador
            _timerController.AdicionarObservador(this);

            // Carregar ou criar usuário
            try
            {
                _usuarioController.CarregarOuCriarUsuario("Usuário");
            }
            catch (Exception excecao)
            {
                MessageBox.Show("Erro ao carregar usuário: " + excecao.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarInterface()
        {
            // Atualizar título
            AtualizarTitulo();
            
            // Atualizar display do tempo inicial
            AtualizarTempoInicial();
        }

        private void CarregarTarefas()
        {
            cmbTarefas.Items.Clear();
            cmbTarefas.Items.Add(new TarefaComboBoxItem("Nenhuma tarefa", null));
            
            // Mostrar apenas tarefas pendentes (não concluídas) para seleção
            List<Tarefa> tarefasPendentes = _tarefaController.ObterTarefasPendentes();
            foreach (Tarefa tarefa in tarefasPendentes)
            {
                cmbTarefas.Items.Add(new TarefaComboBoxItem(tarefa.Titulo, tarefa));
            }
            
            cmbTarefas.SelectedIndex = 0;
        }

        private void CmbTipoSessao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            AtualizarTitulo();
            AtualizarTempoInicial();
            
            // Desabilitar seleção de tarefa para pausas
            bool isTrabalho = cmbTipoSessao.SelectedIndex == 0;
            cmbTarefas.Enabled = isTrabalho;
            txtNovaTarefaRapida.Enabled = isTrabalho;
            btnCriarTarefaRapida.Enabled = isTrabalho;
            
            if (!isTrabalho)
            {
                lblTarefaAtual.Text = "Tarefa Atual: Nenhuma (pausa)";
                lblTarefaAtual.ForeColor = Color.Gray;
            }
        }

        private void CmbTarefas_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbTarefas.SelectedItem is TarefaComboBoxItem)
            {
                TarefaComboBoxItem item = (TarefaComboBoxItem)cmbTarefas.SelectedItem;
                if (item.Tarefa != null)
                {
                    lblTarefaAtual.Text = "Tarefa Atual: " + item.Tarefa.Titulo;
                    lblTarefaAtual.ForeColor = CorTexto;
                }
                else
                {
                    lblTarefaAtual.Text = "Tarefa Atual: Nenhuma";
                    lblTarefaAtual.ForeColor = Color.Gray;
                }
            }
        }

        private void AtualizarTitulo()
        {
            if (cmbTipoSessao != null)
            {
                string tipoSessao = cmbTipoSessao.SelectedItem?.ToString() ?? "Trabalho";
                lblTitulo.Text = "Sessao de " + tipoSessao;
            }
            else
            {
                lblTitulo.Text = "Sessao de Trabalho";
            }
        }

        private void AtualizarTempoInicial()
        {
            if (cmbTipoSessao == null) return;
            
            Configuracao configuracao = Configuracao.ObterInstancia();
            int tempoInicial = 0;
            
            switch (cmbTipoSessao.SelectedIndex)
            {
                case 0: // Trabalho
                    tempoInicial = configuracao.TempoTrabalho;
                    break;
                case 1: // Pausa Curta
                    tempoInicial = configuracao.TempoPausaCurta;
                    break;
                case 2: // Pausa Longa
                    tempoInicial = configuracao.TempoPausaLonga;
                    break;
            }
            
            // Formatar como MM:SS (tempoInicial agora está em segundos)
            int minutos = tempoInicial / 60;
            int segundos = tempoInicial % 60;
            lblTempo.Text = minutos.ToString("D2") + ":" + segundos.ToString("D2");
        }

        private void AtualizarDisplay()
        {
            if (_usuarioController.Usuario != null)
            {
                var usuario = _usuarioController.Usuario;
                
                lblNivel.Text = "Nivel: " + usuario.Nivel.ToString();
                lblPontos.Text = "Pontos: " + usuario.PontosTotais.ToString("N0");
                lblStreak.Text = "Pomodoros: " + usuario.TotalPomodoros.ToString();
                
                // Calcular pomodoros de hoje (simplificado)
                int pomodorosHoje = usuario.TotalPomodoros;
                lblPomodorosHoje.Text = "Hoje: " + pomodorosHoje.ToString();
            }

            // Atualizar tempo inicial usando valores de Configuracao
            AtualizarTempoInicial();
            
            progressBar.Value = 0;
        }

        private void BtnIniciar_Click(object? sender, EventArgs e)
        {
            try
            {
                // Obter tipo de sessão selecionado
                TipoSessao tipoSessao = TipoSessao.Trabalho;
                switch (cmbTipoSessao.SelectedIndex)
                {
                    case 0:
                        tipoSessao = TipoSessao.Trabalho;
                        break;
                    case 1:
                        tipoSessao = TipoSessao.PausaCurta;
                        break;
                    case 2:
                        tipoSessao = TipoSessao.PausaLonga;
                        break;
                }

                Tarefa? tarefaSelecionada = null;
                
                // Só selecionar tarefa se for sessão de trabalho
                if (tipoSessao == TipoSessao.Trabalho)
                {
                    if (cmbTarefas.SelectedItem is TarefaComboBoxItem)
                    {
                        TarefaComboBoxItem item = (TarefaComboBoxItem)cmbTarefas.SelectedItem;
                        if (item.Tarefa != null)
                        {
                            tarefaSelecionada = item.Tarefa;
                        }
                    }
                    
                    if (tarefaSelecionada != null)
                    {
                        // Verificar se a tarefa está concluída
                        if (tarefaSelecionada.Concluida)
                        {
                            MessageBox.Show(
                                "Não é possível iniciar um pomodoro em uma tarefa concluída.\n\n" +
                                "Tarefa: " + tarefaSelecionada.Titulo,
                                "Tarefa Concluída",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }
                    }
                }

                _timerController.IniciarSessao(tipoSessao, tarefaSelecionada);
            }
            catch (Exception excecao)
            {
                MessageBox.Show($"Erro ao iniciar sessão: {excecao.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPausar_Click(object? sender, EventArgs e)
        {
            if (_timerController.EstaPausado)
            {
                _timerController.RetomarSessao();
                btnPausar.Text = "PAUSAR";
                lblStatus.Text = "Sessao em andamento...";
                lblStatus.ForeColor = CorSucesso;
            }
            else
            {
                _timerController.PausarSessao();
                btnPausar.Text = "RETOMAR";
                lblStatus.Text = "Sessao pausada";
                lblStatus.ForeColor = CorAviso;
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            _timerController.CancelarSessao();
            btnIniciar.Enabled = true;
            btnPausar.Enabled = false;
            btnCancelar.Enabled = false;
            btnPausar.Text = "PAUSAR";
            cmbTarefas.Enabled = cmbTipoSessao.SelectedIndex == 0; // Habilitar apenas se for trabalho
            cmbTipoSessao.Enabled = true;
            txtNovaTarefaRapida.Enabled = cmbTipoSessao.SelectedIndex == 0;
            btnCriarTarefaRapida.Enabled = cmbTipoSessao.SelectedIndex == 0;
            lblStatus.Text = "Sessao cancelada";
            lblStatus.ForeColor = CorTexto;
            AtualizarTitulo(); // Restaurar título do modo
            AtualizarDisplay();
        }

        public void Notificar(string evento, object? dados)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string, object?>(Notificar), evento, dados);
                return;
            }

            switch (evento)
            {
                case "TICK":
                    if (dados is int segundos)
                    {
                        int minutos = segundos / 60;
                        int segs = segundos % 60;
                        lblTempo.Text = minutos.ToString("D2") + ":" + segs.ToString("D2");
                        
                        // Atualizar título durante a sessão
                        if (_timerController.SessaoAtual != null)
                        {
                            string tipoSessao = "";
                            switch (_timerController.SessaoAtual.Tipo)
                            {
                                case TipoSessao.Trabalho:
                                    tipoSessao = "Sessao de Trabalho";
                                    break;
                                case TipoSessao.PausaCurta:
                                    tipoSessao = "Pausa Curta";
                                    break;
                                case TipoSessao.PausaLonga:
                                    tipoSessao = "Pausa Longa";
                                    break;
                                default:
                                    tipoSessao = "Sessao";
                                    break;
                            }
                            lblTitulo.Text = tipoSessao;
                        }

                        if (_timerController.SessaoAtual != null)
                        {
                            int totalSegundos = _timerController.SessaoAtual.DuracaoSegundos;
                            int decorridos = totalSegundos - segundos;
                            progressBar.Value = Math.Min(100, Math.Max(0, (int)((decorridos / (double)totalSegundos) * 100)));
                        }
                    }
                    break;

                case "SESSAO_INICIADA":
                    // Atualizar interface quando sessão inicia
                    btnIniciar.Enabled = false;
                    btnPausar.Enabled = true;
                    btnCancelar.Enabled = true;
                    cmbTarefas.Enabled = false;
                    cmbTipoSessao.Enabled = false;
                    txtNovaTarefaRapida.Enabled = false;
                    btnCriarTarefaRapida.Enabled = false;
                    lblStatus.Text = "Sessao em andamento...";
                    lblStatus.ForeColor = CorSucesso;
                    AtualizarTitulo();
                    break;

                case "SESSAO_FINALIZADA":
                    btnIniciar.Enabled = true;
                    btnPausar.Enabled = false;
                    btnCancelar.Enabled = false;
                    btnPausar.Text = "PAUSAR";
                    cmbTarefas.Enabled = cmbTipoSessao.SelectedIndex == 0; // Habilitar apenas se for trabalho
                    cmbTipoSessao.Enabled = true;
                    txtNovaTarefaRapida.Enabled = cmbTipoSessao.SelectedIndex == 0;
                    btnCriarTarefaRapida.Enabled = cmbTipoSessao.SelectedIndex == 0;
                    lblStatus.Text = "Sessao finalizada!";
                    lblStatus.ForeColor = CorSucesso;
                    AtualizarTitulo(); // Restaurar título do modo

                    if (dados != null)
                    {
                        if (dados is DadosSessaoFinalizada dadosFinalizados)
                        {
                            Sessao sessao = dadosFinalizados.Sessao;
                            int pontos = dadosFinalizados.Pontos;
                            bool completouTodosPomodoros = dadosFinalizados.CompletouTodosPomodoros;

                            if (sessao != null && _usuarioController.Usuario != null)
                            {
                                _usuarioController.AdicionarPontos(pontos);
                                if (sessao.Tipo == TipoSessao.Trabalho)
                                {
                                    _usuarioController.IncrementarPomodoros(sessao.DuracaoSegundos);
                                }

                                // Salvar a tarefa se foi modificada (pomodoros gastos incrementados)
                                if (sessao is SessaoTrabalho)
                                {
                                    SessaoTrabalho sessaoTrabalho = (SessaoTrabalho)sessao;
                                    if (sessaoTrabalho.Tarefa != null)
                                    {
                                        // Atualizar a tarefa no controller para salvar as alterações
                                        _tarefaController.AtualizarTarefa(sessaoTrabalho.Tarefa);
                                    }
                                }

                                // Verificar se completou todos os pomodoros da tarefa
                                if (completouTodosPomodoros)
                                {
                                    if (sessao is SessaoTrabalho)
                                    {
                                        SessaoTrabalho sessaoTrabalho = (SessaoTrabalho)sessao;
                                        if (sessaoTrabalho.Tarefa != null)
                                        {
                                            Tarefa tarefa = sessaoTrabalho.Tarefa;
                                            MostrarAlertaConclusaoTarefa(tarefa);
                                        }
                                    }
                                }

                                // Verificar conquistas
                                List<Conquista> novasConquistas = _conquistaController.VerificarConquistas(_usuarioController.Usuario);
                                _usuarioController.SalvarUsuario();
                                if (novasConquistas.Count > 0)
                                {
                                    string msg = "Conquista desbloqueada!\n\n";
                                    foreach (Conquista conquista in novasConquistas)
                                    {
                                        msg += conquista.Nome + " - " + conquista.Descricao + "\n";
                                    }
                                    MessageBox.Show(msg, "Conquista!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                
                                // Garantir que o usuário seja salvo após todas as modificações
                                _usuarioController.SalvarUsuario();
                            }
                        }
                    }

                    AtualizarDisplay();
                    CarregarTarefas();
                    break;

                case "SESSAO_PAUSADA":
                    lblStatus.Text = "Sessao pausada";
                    lblStatus.ForeColor = CorAviso;
                    break;

                case "SESSAO_RETOMADA":
                    lblStatus.Text = "Sessao em andamento...";
                    lblStatus.ForeColor = CorSucesso;
                    break;
            }
        }

        private void BtnTarefas_Click(object? sender, EventArgs e)
        {
            var frmTarefas = new FrmTarefas(_tarefaController);
            frmTarefas.ShowDialog();
            CarregarTarefas();
        }

        private void BtnConquistas_Click(object? sender, EventArgs e)
        {
            var frmConquistas = new FrmConquistas(_conquistaController, _usuarioController, _tarefaController);
            frmConquistas.ShowDialog();
        }

        private void BtnConfiguracoes_Click(object? sender, EventArgs e)
        {
            var frmConfiguracoes = new FrmConfiguracoes();
            frmConfiguracoes.ShowDialog();
            ConfigurarInterface();
            AtualizarDisplay();
        }

        private void BtnCriarTarefaRapida_Click(object? sender, EventArgs e)
        {
            CriarTarefaRapida();
        }

        private void TxtNovaTarefaRapida_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CriarTarefaRapida();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CriarTarefaRapida()
        {
            string nomeTarefa = txtNovaTarefaRapida.Text.Trim();
            
            // Ignorar se for o texto placeholder
            if (nomeTarefa == "Digite o nome da tarefa..." || string.IsNullOrWhiteSpace(nomeTarefa))
            {
                MessageBox.Show("Digite o nome da tarefa para criar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Criar tarefa com 2 pomodoros estimados por padrão
                Tarefa novaTarefa = _tarefaController.CriarTarefa(nomeTarefa, 2);
                
                // Limpar campo e recarregar lista
                txtNovaTarefaRapida.Text = "Digite o nome da tarefa...";
                txtNovaTarefaRapida.ForeColor = Color.Gray;
                CarregarTarefas();
                
                // Selecionar a tarefa recém-criada
                for (int i = 0; i < cmbTarefas.Items.Count; i++)
                {
                    if (cmbTarefas.Items[i] is TarefaComboBoxItem)
                    {
                        TarefaComboBoxItem item = (TarefaComboBoxItem)cmbTarefas.Items[i];
                        if (item.Tarefa != null)
                        {
                            if (item.Tarefa.Id == novaTarefa.Id)
                            {
                                cmbTarefas.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }

                MessageBox.Show(
                    "Tarefa '" + novaTarefa.Titulo + "' criada com sucesso!\n\n" +
                    "Pomodoros estimados: " + novaTarefa.PomodorosEstimados.ToString(),
                    "Tarefa Criada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception excecao)
            {
                MessageBox.Show("Erro ao criar tarefa: " + excecao.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarAlertaConclusaoTarefa(Tarefa tarefa)
        {
            // Criar um formulário customizado para ter mais controle sobre os botões
            using (var form = new Form())
            {
                form.Text = "Tarefa Completa!";
                form.Size = new Size(520, 240);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.BackColor = Color.White;

                var lblMensagem = new Label
                {
                    Text = $"Parabens! Voce completou todos os pomodoros estimados da tarefa {tarefa.Titulo}\n\n" +
                           $"Pomodoros completados: {tarefa.PomodorosGastos}/{tarefa.PomodorosEstimados}",
                    Location = new Point(20, 20),
                    Size = new Size(400, 80),
                    Font = new Font("Segoe UI", 10)
                };

                var lblPergunta = new Label
                {
                    Text = "O que deseja fazer?",
                    Location = new Point(20, 110),
                    Size = new Size(400, 25),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };

                var btnConcluir = new Button
                {
                    Text = "Concluir Tarefa",
                    Location = new Point(20, 145),
                    Size = new Size(120, 35),
                    Font = new Font("Segoe UI", 9),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Yes
                };
                btnConcluir.FlatAppearance.BorderSize = 0;

                var btnEstender = new Button
                {
                    Text = "Estender Pomodoros",
                    Location = new Point(155, 145),
                    Size = new Size(140, 35),
                    Font = new Font("Segoe UI", 9),
                    BackColor = Color.FromArgb(241, 196, 15),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.No
                };
                btnEstender.FlatAppearance.BorderSize = 0;

                var btnCancelar = new Button
                {
                    Text = "Continuar Trabalhando",
                    Location = new Point(305, 145),
                    Size = new Size(180, 35),
                    Font = new Font("Segoe UI", 9),
                    DialogResult = DialogResult.Cancel
                };

                form.Controls.AddRange(new Control[] { lblMensagem, lblPergunta, btnConcluir, btnEstender, btnCancelar });
                form.AcceptButton = btnConcluir;

                var resultado = form.ShowDialog();

                if (resultado == DialogResult.Yes)
                {
                    // Concluir a tarefa
                    try
                    {
                        _tarefaController.ConcluirTarefa(tarefa.Id);
                        MessageBox.Show(
                            $"Tarefa '{tarefa.Titulo}' marcada como concluida!",
                            "Tarefa Concluida",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        CarregarTarefas();
                    }
                    catch (Exception excecao)
                    {
                        MessageBox.Show($"Erro ao concluir tarefa: {excecao.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else if (resultado == DialogResult.No)
                {
                    // Estender pomodoros
                    using (var formExtender = new Form())
                    {
                        formExtender.Text = "Estender Pomodoros";
                        formExtender.Size = new Size(380, 180);
                        formExtender.StartPosition = FormStartPosition.CenterParent;
                        formExtender.FormBorderStyle = FormBorderStyle.FixedDialog;
                        formExtender.MaximizeBox = false;
                        formExtender.MinimizeBox = false;

                        var lbl = new Label
                        {
                            Text = $"Quantos pomodoros adicionais deseja adicionar a '{tarefa.Titulo}'?",
                            Location = new Point(20, 20),
                            Size = new Size(340, 40),
                            Font = new Font("Segoe UI", 9)
                        };

                        var numPomodoros = new NumericUpDown
                        {
                            Location = new Point(20, 70),
                            Size = new Size(100, 25),
                            Minimum = 1,
                            Maximum = 20,
                            Value = 2,
                            Font = new Font("Segoe UI", 10)
                        };

                        var btnOk = new Button
                        {
                            Text = "Adicionar",
                            Location = new Point(180, 110),
                            Size = new Size(90, 30),
                            Font = new Font("Segoe UI", 9),
                            BackColor = Color.FromArgb(46, 204, 113),
                            ForeColor = Color.White,
                            FlatStyle = FlatStyle.Flat,
                            DialogResult = DialogResult.OK
                        };
                        btnOk.FlatAppearance.BorderSize = 0;

                        var btnCancel = new Button
                        {
                            Text = "Cancelar",
                            Location = new Point(280, 110),
                            Size = new Size(80, 30),
                            Font = new Font("Segoe UI", 9),
                            DialogResult = DialogResult.Cancel
                        };

                        formExtender.Controls.AddRange(new Control[] { lbl, numPomodoros, btnOk, btnCancel });
                        formExtender.AcceptButton = btnOk;
                        formExtender.CancelButton = btnCancel;

                        if (formExtender.ShowDialog() == DialogResult.OK)
                        {
                            int pomodorosAdicionais = (int)numPomodoros.Value;
                            int novoTotal = tarefa.PomodorosEstimados + pomodorosAdicionais;
                            _tarefaController.EstenderPomodoros(tarefa.Id, pomodorosAdicionais);
                            MessageBox.Show(
                                $"Pomodoros estendidos! Agora a tarefa tem {novoTotal} pomodoros estimados.",
                                "Pomodoros Estendidos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            CarregarTarefas();
                        }
                    }
                }
                // Se Cancelar, não faz nada (continua trabalhando)
            }
        }
    }
}
