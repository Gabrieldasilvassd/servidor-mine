using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ServidorMine
{
    class LauncherForm : Form
    {
        readonly Config config;
        readonly ServidorProcesso srv = new ServidorProcesso();
        readonly SortedSet<string> jogadores = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        readonly List<DateTime> quedas = new List<DateTime>();
        readonly List<string> historico = new List<string>();
        int histPos;
        bool reiniciarDepois, fecharDepois, sairDeVerdade, ocupado, avisouBandeja;
        string javaVerificado = "";

        static readonly Regex Ansi = new Regex(@"\x1B\[[0-9;]*[A-Za-z]");
        static readonly Regex Entrou = new Regex(@"\]: (\w{2,16}) joined the game");
        static readonly Regex Saiu = new Regex(@"\]: (\w{2,16}) left the game");

        TitlePanel titulo;
        McButton bLigar, bDesligar, bReiniciar, bJogar, bPasta;
        McButton[] abas;
        Control[] paginas;
        Panel conteudo;
        RichTextBox console;
        TextBox comando;
        ListBox lstJogadores;
        McButton bKick, bOp, bDeop, bMsg;
        ListView lvBackups;
        McButton bBackupAgora, bRestaurar, bApagar, bAbrirBackups;
        ShadowLabel lblBackups;
        TextBox tDir, tJava, tMc;
        NumericUpDown nMem, nManter;
        CheckBox cAuto, cBackupDesligar, cBandeja, cAvisos;
        ShadowLabel lblEndereco, lblRodape;
        NotifyIcon bandeja;
        WinTimer uiTimer, statsTimer;

        public LauncherForm()
        {
            config = Config.Load();
            Text = Programa.Titulo + " - Slimefun no Folia";
            Width = 1120; Height = 760; MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;
            BackgroundImage = Tex.Dirt(4, 0.32f);
            BackgroundImageLayout = ImageLayout.Tile;
            ForeColor = Mc.Gray; Font = McFont.Get(10f);
            Icon = Tex.Icone;

            titulo = new TitlePanel { Dock = DockStyle.Top, Height = 120 };

            // ações principais
            FlowLayoutPanel acoes = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(14, 4, 14, 2), BackColor = Color.Transparent };
            bLigar = Botao("Ligar", 140, delegate { Ligar(); });
            bDesligar = Botao("Desligar", 140, delegate { Desligar(false); });
            bReiniciar = Botao("Reiniciar", 140, delegate { Desligar(true); });
            bJogar = Botao("Jogar", 140, delegate { Jogar(); });
            bPasta = Botao("Abrir pasta", 140, delegate { AbrirPasta(config.ServerDir); });
            bLigar.Accent = Mc.Green; bJogar.Accent = Mc.Aqua;
            acoes.Controls.AddRange(new Control[] { bLigar, bDesligar, bReiniciar, bJogar, bPasta });

            // abas
            FlowLayoutPanel barraAbas = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(14, 2, 14, 0), BackColor = Color.Transparent };
            string[] nomes = { "Console", "Jogadores", "Backups", "Ajustes" };
            abas = new McButton[nomes.Length];
            for (int i = 0; i < nomes.Length; i++)
            {
                int idx = i;
                abas[i] = new McButton { Text = nomes[i], Width = 150, Height = 36, Margin = new Padding(3, 3, 3, 0), Aba = true };
                abas[i].Click += delegate { MostrarAba(idx); };
                barraAbas.Controls.Add(abas[i]);
            }

            conteudo = new Panel { Dock = DockStyle.Fill, Padding = new Padding(17, 6, 17, 4), BackColor = Color.Transparent };
            paginas = new Control[] { CriarConsole(), CriarJogadores(), CriarBackups(), CriarAjustes() };
            foreach (Control p in paginas) { p.Dock = DockStyle.Fill; p.Visible = false; conteudo.Controls.Add(p); }

            // rodapé
            Panel rodape = new Panel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(16, 4, 16, 4), BackColor = Color.Transparent };
            lblEndereco = new ShadowLabel { Location = new Point(16, 6), ForeColor = Mc.Yellow, Cursor = Cursors.Hand };
            lblEndereco.Click += delegate { CopiarEndereco(); };
            lblRodape = new ShadowLabel { ForeColor = Mc.DarkGray, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            rodape.Controls.Add(lblEndereco); rodape.Controls.Add(lblRodape);
            rodape.Resize += delegate { lblRodape.Location = new Point(rodape.Width - lblRodape.Width - 16, 6); };

            Controls.Add(conteudo); Controls.Add(rodape); Controls.Add(barraAbas); Controls.Add(acoes); Controls.Add(titulo);

            CriarBandeja();

            uiTimer = new WinTimer { Interval = 120 };
            uiTimer.Tick += delegate { LerConsole(); };
            uiTimer.Start();
            statsTimer = new WinTimer { Interval = 1000 };
            statsTimer.Tick += delegate { AtualizarEstatisticas(); };
            statsTimer.Start();

            FormClosing += AoFechar;
            Resize += delegate
            {
                if (WindowState == FormWindowState.Minimized && config.MinimizeToTray)
                {
                    Hide();
                    if (!avisouBandeja) { avisouBandeja = true; Avisar("O launcher continua aqui", "Clique duas vezes no ícone para abrir de novo.", ToolTipIcon.Info, true); }
                }
            };
            Shown += delegate
            {
                MostrarAba(0);
                Log("Bem-vindo ao " + Programa.Titulo + " v" + Programa.Versao + "! Clique em Ligar para iniciar o servidor.", Mc.Aqua);
                Log("Comandos do console vão na caixa de baixo (Enter envia, setas ↑/↓ repetem os anteriores).", Mc.DarkGray);
                if (config.ServerDir == "") Log("Pasta do servidor não encontrada: vá em Ajustes e escolha a pasta que tem o folia.jar.", Mc.Gold);
                AtualizarTela();
                CarregarBackups();
            };
        }

        // ================= construção das páginas =================

        McButton Botao(string texto, int largura, EventHandler click)
        {
            McButton b = new McButton { Text = texto, Width = largura, Height = 42, Margin = new Padding(3) };
            b.Click += click;
            return b;
        }

        Control CriarConsole()
        {
            Panel p = new Panel { BackColor = Color.Transparent };
            console = new RichTextBox { ReadOnly = true, BackColor = Mc.Box, ForeColor = Mc.Gray, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10f), WordWrap = false, DetectUrls = false };
            McFrame frame = new McFrame(console) { Dock = DockStyle.Fill };
            Panel linha = new Panel { Dock = DockStyle.Bottom, Height = 40, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
            comando = new TextBox { BackColor = Mc.Field, ForeColor = Mc.White, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 12f) };
            comando.KeyDown += TeclaComando;
            McFrame fc = new McFrame(comando) { Dock = DockStyle.Fill };
            McButton limpar = new McButton { Text = "Limpar", Dock = DockStyle.Right, Width = 100 };
            limpar.Click += delegate { console.Clear(); };
            linha.Controls.Add(fc); linha.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 6, BackColor = Color.Transparent }); linha.Controls.Add(limpar);
            p.Controls.Add(frame); p.Controls.Add(linha);
            return p;
        }

        Control CriarJogadores()
        {
            Panel p = new Panel { BackColor = Color.Transparent };
            lstJogadores = new ListBox { BackColor = Mc.Box, ForeColor = Mc.White, BorderStyle = BorderStyle.None, Font = McFont.Get(12f), IntegralHeight = false, ItemHeight = 28, DrawMode = DrawMode.OwnerDrawFixed };
            lstJogadores.DrawItem += DesenharJogador;
            McFrame frame = new McFrame(lstJogadores) { Dock = DockStyle.Fill };
            FlowLayoutPanel lado = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 200, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10, 0, 0, 0), BackColor = Color.Transparent };
            bMsg = Botao("Mensagem", 180, delegate { ComJogador(n => { string m = Perguntar("Mensagem para " + n + ":"); if (m != null) Comando("tell " + n + " " + m); }); });
            bOp = Botao("Dar OP", 180, delegate { ComJogador(n => Comando("op " + n)); });
            bDeop = Botao("Tirar OP", 180, delegate { ComJogador(n => Comando("deop " + n)); });
            bKick = Botao("Expulsar", 180, delegate { ComJogador(n => { if (Confirmar("Expulsar " + n + " do servidor?")) Comando("kick " + n); }); });
            McButton todos = Botao("Mensagem a todos", 180, delegate { string m = Perguntar("Mensagem para todos (aparece no chat):"); if (m != null) Comando("say " + m); });
            bKick.Accent = Mc.Red;
            lado.Controls.AddRange(new Control[] { bMsg, bOp, bDeop, bKick, todos });
            p.Controls.Add(frame); p.Controls.Add(lado);
            return p;
        }

        Control CriarBackups()
        {
            Panel p = new Panel { BackColor = Color.Transparent };
            lvBackups = new ListView { View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false, BackColor = Mc.Box, ForeColor = Mc.White, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10.5f), OwnerDraw = true, HeaderStyle = ColumnHeaderStyle.Nonclickable };
            lvBackups.Columns.Add("Backup", 430); lvBackups.Columns.Add("Data", 200); lvBackups.Columns.Add("Tamanho", 120);
            lvBackups.DrawColumnHeader += delegate(object s, DrawListViewColumnHeaderEventArgs e)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 40, 40))) e.Graphics.FillRectangle(b, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, McFont.Get(10f), new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height), Mc.Yellow, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
            lvBackups.DrawItem += delegate(object s, DrawListViewItemEventArgs e) { e.DrawDefault = true; };
            lvBackups.DrawSubItem += delegate(object s, DrawListViewSubItemEventArgs e) { e.DrawDefault = true; };
            McFrame frame = new McFrame(lvBackups) { Dock = DockStyle.Fill };
            FlowLayoutPanel lado = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 200, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10, 0, 0, 0), BackColor = Color.Transparent };
            bBackupAgora = Botao("Fazer backup", 180, delegate { FazerBackup("backup", null); });
            bRestaurar = Botao("Restaurar", 180, delegate { Restaurar(); });
            bApagar = Botao("Apagar", 180, delegate { ApagarBackup(); });
            bAbrirBackups = Botao("Abrir pasta", 180, delegate { Directory.CreateDirectory(Backups.Pasta(config.ServerDir)); AbrirPasta(Backups.Pasta(config.ServerDir)); });
            bBackupAgora.Accent = Mc.Green; bApagar.Accent = Mc.Red;
            lblBackups = new ShadowLabel { ForeColor = Mc.DarkGray, Font = McFont.Get(9f), Margin = new Padding(6, 10, 0, 0) };
            lado.Controls.AddRange(new Control[] { bBackupAgora, bRestaurar, bApagar, bAbrirBackups, lblBackups });
            p.Controls.Add(frame); p.Controls.Add(lado);
            return p;
        }

        Control CriarAjustes()
        {
            Panel caixa = new Panel { BackColor = Mc.Box, AutoScroll = true };
            int y = 14;
            tDir = Campo(caixa, "Pasta do servidor (a que tem o folia.jar)", config.ServerDir, ref y, true);
            tJava = Campo(caixa, "Java 25 (java.exe) - o Folia 26.3 precisa dele", config.JavaPath, ref y, false);
            tMc = Campo(caixa, "Minecraft Launcher (.exe) - usado pelo botão Jogar", config.MinecraftLauncher, ref y, false);

            Rotulo(caixa, "Memória do servidor (GB)", 16, y + 4);
            nMem = new NumericUpDown { Minimum = 2, Maximum = 64, Value = config.MemoryGb, Location = new Point(300, y), Width = 80, BackColor = Mc.Field, ForeColor = Mc.White, Font = McFont.Get(11f) };
            Rotulo(caixa, "Backups guardados", 420, y + 4);
            nManter = new NumericUpDown { Minimum = 1, Maximum = 100, Value = config.KeepBackups, Location = new Point(620, y), Width = 80, BackColor = Mc.Field, ForeColor = Mc.White, Font = McFont.Get(11f) };
            caixa.Controls.Add(nMem); caixa.Controls.Add(nManter);
            y += 46;

            cAuto = Marcar(caixa, "Religar sozinho se o servidor cair (até 3 vezes em 10 minutos)", config.AutoRestart, ref y);
            cBackupDesligar = Marcar(caixa, "Fazer backup sempre que o servidor desligar", config.BackupOnStop, ref y);
            cBandeja = Marcar(caixa, "Minimizar para a bandeja (perto do relógio)", config.MinimizeToTray, ref y);
            cAvisos = Marcar(caixa, "Avisos do Windows (jogador entrou, servidor caiu, servidor online)", config.Notifications, ref y);
            y += 8;

            McButton salvar = new McButton { Text = "Salvar ajustes", Location = new Point(16, y), Width = 190, Height = 40, Accent = Mc.Green };
            salvar.Click += delegate { SalvarAjustes(); };
            McButton atalho = new McButton { Text = "Atalho na área de trabalho", Location = new Point(220, y), Width = 280, Height = 40 };
            atalho.Click += delegate { CriarAtalho(); };
            McButton pastaLauncher = new McButton { Text = "Pasta do launcher", Location = new Point(514, y), Width = 210, Height = 40 };
            pastaLauncher.Click += delegate { AbrirPasta(Application.StartupPath); };
            caixa.Controls.Add(salvar); caixa.Controls.Add(atalho); caixa.Controls.Add(pastaLauncher);
            return new McFrame(caixa);
        }

        TextBox Campo(Panel caixa, string rotulo, string valor, ref int y, bool pasta)
        {
            Rotulo(caixa, rotulo, 16, y);
            TextBox t = new TextBox { Text = valor, Location = new Point(16, y + 26), Width = 700, BackColor = Mc.Field, ForeColor = Mc.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 10.5f) };
            McButton procurar = new McButton { Text = "Procurar", Location = new Point(726, y + 22), Width = 120, Height = 32 };
            procurar.Click += delegate
            {
                if (pasta)
                {
                    using (FolderBrowserDialog d = new FolderBrowserDialog { SelectedPath = t.Text, Description = rotulo })
                        if (d.ShowDialog(this) == DialogResult.OK) t.Text = d.SelectedPath;
                }
                else
                {
                    using (OpenFileDialog d = new OpenFileDialog { Filter = "Programas (*.exe)|*.exe", FileName = t.Text, Title = rotulo })
                        if (d.ShowDialog(this) == DialogResult.OK) t.Text = d.FileName;
                }
            };
            caixa.Controls.Add(t); caixa.Controls.Add(procurar);
            y += 66;
            return t;
        }

        void Rotulo(Panel caixa, string texto, int x, int y)
        {
            caixa.Controls.Add(new Label { Text = texto, Location = new Point(x, y), AutoSize = true, ForeColor = Mc.Gray, BackColor = Color.Transparent, Font = McFont.Get(10f) });
        }

        CheckBox Marcar(Panel caixa, string texto, bool valor, ref int y)
        {
            CheckBox c = new CheckBox { Text = texto, Checked = valor, Location = new Point(16, y), AutoSize = true, ForeColor = Mc.Gray, BackColor = Color.Transparent, Font = McFont.Get(10f), Cursor = Cursors.Hand };
            caixa.Controls.Add(c);
            y += 32;
            return c;
        }

        void CriarBandeja()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Abrir", null, delegate { Restaurar_Janela(); });
            menu.Items.Add("Ligar o servidor", null, delegate { Ligar(); });
            menu.Items.Add("Desligar o servidor", null, delegate { Desligar(false); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Sair", null, delegate { sairDeVerdade = true; Restaurar_Janela(); Close(); });
            bandeja = new NotifyIcon { Icon = Tex.Icone, Text = Programa.Titulo, Visible = true, ContextMenuStrip = menu };
            bandeja.DoubleClick += delegate { Restaurar_Janela(); };
        }

        void Restaurar_Janela()
        {
            Show();
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_MOSTRAR) { Restaurar_Janela(); return; }
            base.WndProc(ref m);
        }

        void MostrarAba(int i)
        {
            for (int k = 0; k < abas.Length; k++)
            {
                abas[k].Selecionado = k == i;
                paginas[k].Visible = k == i;
            }
            if (i == 0) comando.Focus();
            if (i == 2) CarregarBackups();
        }

        // ================= servidor =================

        void Ligar()
        {
            if (srv.Rodando || ocupado) return;
            if (config.ServerDir == "" || !File.Exists(Path.Combine(config.ServerDir, "folia.jar")))
            {
                Aviso("Não achei o folia.jar. Vá em Ajustes e escolha a pasta do servidor.");
                MostrarAba(3);
                return;
            }
            int porta = ServidorProcesso.Porta(config.ServerDir);
            if (ServidorProcesso.PortaEmUso(porta))
            {
                Aviso("Já tem algo usando a porta " + porta + ".\n\nProvavelmente o servidor já está aberto em outra janela. Feche ele (digite stop naquela janela) e tente de novo.");
                return;
            }
            if (javaVerificado != config.JavaPath)
            {
                Cursor = Cursors.WaitCursor;
                int v = ServidorProcesso.VersaoJava(config.JavaPath);
                Cursor = Cursors.Default;
                if (v == 0) { Aviso("Não consegui rodar o Java em:\n" + config.JavaPath + "\n\nVá em Ajustes e escolha o java.exe do Java 25."); MostrarAba(3); return; }
                if (v < 25 && !Confirmar("Este Java é a versão " + v + ", mas o Folia 26.3 precisa do Java 25.\n\nLigar assim mesmo?")) { MostrarAba(3); return; }
                javaVerificado = config.JavaPath;
            }
            if (!ServidorProcesso.EulaAceita(config.ServerDir))
            {
                if (!Confirmar("Para rodar um servidor de Minecraft é preciso aceitar a EULA da Mojang:\nhttps://aka.ms/MinecraftEULA\n\nVocê aceita?")) return;
                ServidorProcesso.AceitarEula(config.ServerDir);
            }
            try { srv.Iniciar(config); }
            catch (Exception ex) { Aviso("Não consegui iniciar o Java:\n" + ex.Message); return; }
            jogadores.Clear(); AtualizarJogadores();
            console.Clear();
            Log("Ligando o servidor com " + config.MemoryGb + " GB de memória...", Mc.Aqua);
            MostrarAba(0);
            AtualizarTela();
        }

        void Desligar(bool reiniciar)
        {
            if (!srv.Rodando || srv.Estado == Estado.Desligando) return;
            reiniciarDepois = reiniciar;
            Log(reiniciar ? "Reiniciando: salvando o mundo e desligando..." : "Desligando: salvando o mundo...", Mc.Gold);
            srv.Desligar();
            ThreadPool.QueueUserWorkItem(delegate
            {
                if (!srv.AguardarSaida(120000)) srv.Linhas.Enqueue("\u0001LENTO");
            });
            AtualizarTela();
        }

        void Comando(string cmd)
        {
            if (!srv.Rodando) { Log("O servidor está desligado.", Mc.Gold); return; }
            Log("> " + cmd, Mc.Aqua);
            if (cmd == "stop") Desligar(false);
            else if (!srv.Enviar(cmd)) Log("Não consegui enviar o comando.", Mc.Red);
        }

        void TeclaComando(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                if (historico.Count == 0) return;
                histPos = Math.Max(0, Math.Min(historico.Count, histPos + (e.KeyCode == Keys.Up ? -1 : 1)));
                comando.Text = histPos < historico.Count ? historico[histPos] : "";
                comando.SelectionStart = comando.Text.Length;
                return;
            }
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string cmd = comando.Text.Trim();
            if (cmd.StartsWith("/")) cmd = cmd.Substring(1);
            if (cmd == "") return;
            if (historico.Count == 0 || historico[historico.Count - 1] != cmd) historico.Add(cmd);
            histPos = historico.Count;
            Comando(cmd);
            comando.Clear();
        }

        void LerConsole()
        {
            string line;
            int n = 0;
            bool mudou = false;
            while (n < 500 && srv.Linhas.TryDequeue(out line))
            {
                n++;
                if (line == ServidorProcesso.MarcaSaiu) { ServidorSaiu(); continue; }
                if (line == "\u0001LENTO")
                {
                    if (srv.Rodando && Confirmar("O servidor não desligou em 2 minutos.\n\nForçar o fechamento? (pode perder o que não foi salvo)")) srv.Matar();
                    continue;
                }
                line = Ansi.Replace(line, "");
                Color cor = Mc.Gray;
                if (line.Contains("ERROR") || line.Contains("Exception")) cor = Mc.Red;
                else if (line.Contains("WARN")) cor = Mc.Yellow;
                else if (line.Contains("Done (") && srv.Estado == Estado.Ligando)
                {
                    cor = Mc.Green; srv.MarcarOnline(); mudou = true;
                    Avisar("Servidor online", "Pode entrar: " + EnderecoLocal(), ToolTipIcon.Info, false);
                }
                Match m = Entrou.Match(line);
                if (m.Success) { jogadores.Add(m.Groups[1].Value); cor = Mc.Green; mudou = true; Avisar("Jogador entrou", m.Groups[1].Value + " entrou no servidor.", ToolTipIcon.Info, false); }
                m = Saiu.Match(line);
                if (m.Success) { jogadores.Remove(m.Groups[1].Value); cor = Mc.Yellow; mudou = true; }
                Log(line, cor);
            }
            if (mudou) { AtualizarJogadores(); AtualizarTela(); }
        }

        void ServidorSaiu()
        {
            bool esperado = srv.DesligarPedido;
            int code = srv.Saiu();
            jogadores.Clear(); AtualizarJogadores();
            if (esperado)
            {
                Log("Servidor desligado.", Mc.Aqua);
                Action depois = delegate
                {
                    if (fecharDepois) { fecharDepois = false; sairDeVerdade = true; Close(); }
                    else if (reiniciarDepois) { reiniciarDepois = false; Ligar(); }
                };
                if (config.BackupOnStop) FazerBackup("backup", depois);
                else depois();
            }
            else
            {
                Log("O servidor fechou sozinho (código " + code + "). Veja as mensagens acima ou logs\\latest.log.", Mc.Red);
                Avisar("O servidor caiu", "Código " + code + ". " + (config.AutoRestart ? "Tentando religar..." : "Abra o launcher para ver o motivo."), ToolTipIcon.Error, false);
                quedas.Add(DateTime.Now);
                quedas.RemoveAll(d => d < DateTime.Now.AddMinutes(-10));
                if (config.AutoRestart && quedas.Count <= 3)
                {
                    Log("Religando em 10 segundos (queda " + quedas.Count + " de 3 permitidas em 10 minutos)...", Mc.Gold);
                    WinTimer t = new WinTimer { Interval = 10000 };
                    t.Tick += delegate { t.Stop(); t.Dispose(); if (!srv.Rodando) Ligar(); };
                    t.Start();
                }
                else if (config.AutoRestart)
                {
                    Log("Caiu demais em pouco tempo: não vou religar sozinho. Veja o motivo no console.", Mc.Red);
                }
            }
            AtualizarTela();
        }

        void AtualizarEstatisticas()
        {
            if (!srv.Rodando) { titulo.SetDetalhe(""); return; }
            long ram; double cpu;
            srv.Estatisticas(out ram, out cpu);
            TimeSpan up = DateTime.Now - srv.InicioEm;
            string tempo = (int)up.TotalHours + ":" + up.Minutes.ToString("00") + ":" + up.Seconds.ToString("00");
            titulo.SetDetalhe("RAM " + (ram / 1024.0).ToString("0.0") + "/" + config.MemoryGb + " GB   CPU " + cpu.ToString("0") + "%   ligado há " + tempo + "   " + jogadores.Count + (jogadores.Count == 1 ? " jogador" : " jogadores"));
            bandeja.Text = Programa.Titulo + " - " + (srv.Estado == Estado.Online ? "online, " + jogadores.Count + " jogador(es)" : srv.Estado.ToString().ToLowerInvariant());
        }

        void AtualizarTela()
        {
            bool rodando = srv.Rodando;
            switch (rodando ? srv.Estado : Estado.Desligado)
            {
                case Estado.Desligado: titulo.SetStatus("Desligado", Mc.DarkGray, 0, false); break;
                case Estado.Ligando: titulo.SetStatus("Ligando...", Mc.Yellow, 3, true); break;
                case Estado.Desligando: titulo.SetStatus("Desligando...", Mc.Gold, 2, true); break;
                default: titulo.SetStatus("Online", Mc.Green, 5, false); break;
            }
            bLigar.Enabled = !rodando && !ocupado;
            bDesligar.Enabled = rodando && srv.Estado != Estado.Desligando;
            bReiniciar.Enabled = bDesligar.Enabled;
            bool online = rodando && srv.Estado == Estado.Online;
            bKick.Enabled = bOp.Enabled = bDeop.Enabled = bMsg.Enabled = online;
            bBackupAgora.Enabled = bRestaurar.Enabled = bApagar.Enabled = !rodando && !ocupado;
            tDir.Enabled = tJava.Enabled = nMem.Enabled = !rodando;
            lblBackups.Text = rodando ? "Desligue o servidor para fazer ou restaurar backup." : ocupado ? "Trabalhando..." : "Backup = mundo, dados do Slimefun e plugins.";

            lblEndereco.Text = "Entrar: neste PC  " + EnderecoLocal() + "     mesma rede  " + EnderecoRede() + "     (clique para copiar)";
            lblRodape.Text = config.ServerDir == "" ? "(pasta do servidor não configurada)" : config.ServerDir;
            if (lblRodape.Parent != null) lblRodape.Location = new Point(lblRodape.Parent.Width - lblRodape.Width - 16, 6);
        }

        string Porta() { int p = ServidorProcesso.Porta(config.ServerDir); return p == 25565 ? "" : ":" + p; }
        string EnderecoLocal() { return "localhost" + Porta(); }

        string EnderecoRede()
        {
            try
            {
                foreach (IPAddress a in Dns.GetHostAddresses(Dns.GetHostName()))
                    if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) return a + Porta();
            }
            catch (Exception) { }
            return "?";
        }

        void CopiarEndereco()
        {
            try { Clipboard.SetText(EnderecoRede()); Log("Endereço " + EnderecoRede() + " copiado. Passe para quem está na mesma rede (para amigos de fora, veja Hospedar no README).", Mc.Aqua); }
            catch (Exception) { }
        }

        // ================= jogadores =================

        void AtualizarJogadores()
        {
            string sel = lstJogadores.SelectedItem as string;
            lstJogadores.BeginUpdate();
            lstJogadores.Items.Clear();
            foreach (string j in jogadores) lstJogadores.Items.Add(j);
            if (sel != null && jogadores.Contains(sel)) lstJogadores.SelectedItem = sel;
            lstJogadores.EndUpdate();
            abas[1].Text = jogadores.Count == 0 ? "Jogadores" : "Jogadores (" + jogadores.Count + ")";
        }

        void DesenharJogador(object sender, DrawItemEventArgs e)
        {
            e.Graphics.FillRectangle(new SolidBrush((e.State & DrawItemState.Selected) != 0 ? Color.FromArgb(60, 60, 90) : Mc.Box), e.Bounds);
            if (e.Index < 0) return;
            string nome = (string)lstJogadores.Items[e.Index];
            // "cabeça" de pixel colorida a partir do nome
            int h = nome.GetHashCode();
            using (SolidBrush pele = new SolidBrush(Color.FromArgb(200, 150, 110)))
            using (SolidBrush cabelo = new SolidBrush(Color.FromArgb(60 + (h & 0x7F), 40 + ((h >> 8) & 0x5F), 20 + ((h >> 16) & 0x3F))))
            {
                Rectangle head = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 4, 20, 20);
                e.Graphics.FillRectangle(pele, head);
                e.Graphics.FillRectangle(cabelo, head.X, head.Y, head.Width, 6);
                e.Graphics.FillRectangle(Brushes.Black, head.X + 4, head.Y + 10, 4, 3);
                e.Graphics.FillRectangle(Brushes.Black, head.X + 12, head.Y + 10, 4, 3);
            }
            McFont.DrawShadowed(e.Graphics, nome, lstJogadores.Font, Mc.White, new Rectangle(e.Bounds.X + 38, e.Bounds.Y, e.Bounds.Width - 40, e.Bounds.Height), TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        void ComJogador(Action<string> acao)
        {
            string n = lstJogadores.SelectedItem as string;
            if (n == null) { Aviso("Escolha um jogador na lista primeiro."); return; }
            acao(n);
        }

        // ================= backups =================

        void CarregarBackups()
        {
            if (lvBackups == null) return;
            lvBackups.BeginUpdate();
            lvBackups.Items.Clear();
            if (config.ServerDir != "")
                foreach (FileInfo f in Backups.Listar(config.ServerDir))
                {
                    ListViewItem it = new ListViewItem(new string[] { f.Name, f.LastWriteTime.ToString("dd/MM/yyyy HH:mm"), (f.Length / 1024.0 / 1024.0).ToString("0.0") + " MB" });
                    it.Tag = f.FullName;
                    if (f.Name.StartsWith("antes-de-restaurar")) it.ForeColor = Mc.Gold;
                    lvBackups.Items.Add(it);
                }
            lvBackups.EndUpdate();
        }

        void FazerBackup(string prefixo, Action depois)
        {
            if (srv.Rodando || ocupado || config.ServerDir == "") { if (depois != null) depois(); return; }
            ocupado = true; AtualizarTela();
            Log("Fazendo backup...", Mc.Aqua);
            string dir = config.ServerDir; int manter = config.KeepBackups;
            ThreadPool.QueueUserWorkItem(delegate
            {
                string msg; bool ok;
                try { string zip = Backups.Criar(dir, prefixo, manter); msg = "Backup pronto: " + Path.GetFileName(zip) + " (" + (new FileInfo(zip).Length / 1024 / 1024) + " MB)."; ok = true; }
                catch (Exception ex) { msg = "Backup falhou: " + ex.Message; ok = false; }
                BeginInvoke((MethodInvoker)delegate
                {
                    ocupado = false;
                    Log(msg, ok ? Mc.Green : Mc.Red);
                    CarregarBackups(); AtualizarTela();
                    if (depois != null) depois();
                });
            });
        }

        void Restaurar()
        {
            if (lvBackups.SelectedItems.Count == 0) { Aviso("Escolha um backup na lista."); return; }
            string zip = (string)lvBackups.SelectedItems[0].Tag;
            if (!Confirmar("Restaurar " + Path.GetFileName(zip) + "?\n\nO mundo e os dados do Slimefun voltam para como estavam nesse backup. O estado atual é salvo antes num backup \"antes-de-restaurar\", então dá para desfazer.")) return;
            ocupado = true; AtualizarTela();
            Log("Restaurando " + Path.GetFileName(zip) + " (antes, salvando o estado atual)...", Mc.Aqua);
            string dir = config.ServerDir; int manter = config.KeepBackups;
            ThreadPool.QueueUserWorkItem(delegate
            {
                string msg; bool ok;
                try { string seg = Backups.Restaurar(dir, zip, manter); msg = "Restaurado. O estado anterior ficou em " + Path.GetFileName(seg) + "."; ok = true; }
                catch (Exception ex) { msg = "Restauração falhou: " + ex.Message + " (o estado anterior está no backup antes-de-restaurar)."; ok = false; }
                BeginInvoke((MethodInvoker)delegate { ocupado = false; Log(msg, ok ? Mc.Green : Mc.Red); CarregarBackups(); AtualizarTela(); });
            });
        }

        void ApagarBackup()
        {
            if (lvBackups.SelectedItems.Count == 0) { Aviso("Escolha um backup na lista."); return; }
            string zip = (string)lvBackups.SelectedItems[0].Tag;
            if (!Confirmar("Apagar " + Path.GetFileName(zip) + "? Vai para a Lixeira.")) return;
            try
            {
                Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(zip, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
                Log("Backup " + Path.GetFileName(zip) + " foi para a Lixeira.", Mc.Aqua);
            }
            catch (Exception ex) { Aviso("Não consegui apagar: " + ex.Message); }
            CarregarBackups();
        }

        // ================= ajustes, jogar, atalho =================

        void SalvarAjustes()
        {
            if (!srv.Rodando)
            {
                config.ServerDir = tDir.Text.Trim();
                config.JavaPath = tJava.Text.Trim();
                config.MemoryGb = (int)nMem.Value;
            }
            config.MinecraftLauncher = tMc.Text.Trim();
            config.KeepBackups = (int)nManter.Value;
            config.AutoRestart = cAuto.Checked;
            config.BackupOnStop = cBackupDesligar.Checked;
            config.MinimizeToTray = cBandeja.Checked;
            config.Notifications = cAvisos.Checked;
            try { config.Save(); Log("Ajustes salvos.", Mc.Green); }
            catch (Exception ex) { Aviso("Não consegui salvar launcher.ini: " + ex.Message); }
            if (config.ServerDir != "" && !File.Exists(Path.Combine(config.ServerDir, "folia.jar"))) Log("Atenção: a pasta escolhida não tem folia.jar.", Mc.Gold);
            AtualizarTela(); CarregarBackups();
        }

        void Jogar()
        {
            string exe = config.MinecraftLauncher;
            if (exe == "" || !File.Exists(exe)) { Aviso("Não achei o Minecraft Launcher. Vá em Ajustes e escolha o executável dele."); MostrarAba(3); return; }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe) };
                // o launcher do CurseForge guarda as coisas na pasta dele; apontar para a .minecraft, onde está o perfil do servidor
                string mc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");
                if (exe.ToLowerInvariant().Contains("curseforge") && Directory.Exists(mc)) psi.Arguments = "--workDir \"" + mc + "\"";
                Process.Start(psi);
                Log("Abrindo o Minecraft. Escolha a instalação \"Slimefun Folia 26.3\" e entre em Multijogador → " + EnderecoLocal() + ".", Mc.Purple);
            }
            catch (Exception ex) { Aviso("Não consegui abrir o Minecraft:\n" + ex.Message); }
        }

        void CriarAtalho()
        {
            try
            {
                string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Programa.Titulo + ".lnk");
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object atalho = t.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type a = atalho.GetType();
                a.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, atalho, new object[] { Application.ExecutablePath });
                a.InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, atalho, new object[] { Application.StartupPath });
                a.InvokeMember("Description", System.Reflection.BindingFlags.SetProperty, null, atalho, new object[] { "Launcher do servidor Slimefun no Folia" });
                a.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, atalho, null);
                Log("Atalho \"" + Programa.Titulo + "\" criado na área de trabalho.", Mc.Green);
            }
            catch (Exception ex) { Aviso("Não consegui criar o atalho: " + ex.Message); }
        }

        void AbrirPasta(string dir)
        {
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) Process.Start("explorer.exe", "\"" + dir + "\"");
        }

        // ================= utilidades =================

        void Log(string text, Color cor)
        {
            if (console.TextLength > 600000) { console.Select(0, console.TextLength / 2); console.SelectedText = ""; }
            console.SelectionStart = console.TextLength;
            console.SelectionLength = 0;
            console.SelectionColor = cor;
            console.AppendText(text + "\n");
            console.ScrollToCaret();
        }

        void Avisar(string titulo, string texto, ToolTipIcon icone, bool sempre)
        {
            if (!config.Notifications && !sempre) return;
            if (!sempre && Visible && ContainsFocus) return; // a janela está à frente: não precisa
            bandeja.ShowBalloonTip(4000, titulo, texto, icone);
        }

        void Aviso(string texto) { MessageBox.Show(this, texto, Programa.Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        bool Confirmar(string texto) { return MessageBox.Show(this, texto, Programa.Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes; }

        string Perguntar(string pergunta)
        {
            using (Form f = new Form { Text = Programa.Titulo, Width = 520, Height = 180, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackgroundImage = Tex.Dirt(4, 0.32f), Icon = Tex.Icone, AutoScaleMode = AutoScaleMode.Dpi })
            {
                f.Controls.Add(new Label { Text = pergunta, Location = new Point(14, 14), AutoSize = true, ForeColor = Mc.Gray, BackColor = Color.Transparent, Font = McFont.Get(10f) });
                TextBox t = new TextBox { Location = new Point(14, 44), Width = 476, BackColor = Mc.Field, ForeColor = Mc.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 11f) };
                McButton ok = new McButton { Text = "Enviar", Location = new Point(380, 82), Width = 110, Height = 36, Accent = Mc.Green };
                ok.Click += delegate { f.DialogResult = DialogResult.OK; f.Close(); };
                t.KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; f.DialogResult = DialogResult.OK; f.Close(); } };
                f.Controls.Add(t); f.Controls.Add(ok);
                return f.ShowDialog(this) == DialogResult.OK && t.Text.Trim() != "" ? t.Text.Trim() : null;
            }
        }

        void AoFechar(object sender, FormClosingEventArgs e)
        {
            // fechar no X com a bandeja ligada só esconde (a não ser que o Windows esteja desligando)
            if (!sairDeVerdade && config.MinimizeToTray && e.CloseReason == CloseReason.UserClosing && srv.Rodando)
            {
                e.Cancel = true;
                Hide();
                Avisar("O servidor continua ligado", "O launcher foi para a bandeja. Para sair, use Sair no menu do ícone.", ToolTipIcon.Info, true);
                return;
            }
            if (ocupado) { e.Cancel = true; Aviso("Espere o backup terminar."); return; }
            if (srv.Rodando)
            {
                e.Cancel = true;
                if (fecharDepois) return;
                if (Confirmar("O servidor está ligado. Desligar (salvando o mundo) e fechar o launcher?"))
                {
                    fecharDepois = true;
                    Desligar(false);
                }
                else sairDeVerdade = false;
                return;
            }
            bandeja.Visible = false;
            bandeja.Dispose();
        }
    }
}
