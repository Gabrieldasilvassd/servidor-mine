// Servidor Mine - launcher do servidor Slimefun no Folia.
// Liga/desliga/reinicia o servidor, mostra o console, faz backup e abre o Minecraft para jogar.
// Compila com o csc do .NET Framework 4 que vem no Windows (C# 5): veja compilar.ps1.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace ServidorMine
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LauncherForm());
        }
    }

    /// <summary>Configuração salva em launcher.ini, ao lado do .exe.</summary>
    class Config
    {
        public string ServerDir = "";
        public string JavaPath = "";
        public int MemoryGb = 4;
        public string MinecraftLauncher = "";

        static string FilePath { get { return Path.Combine(Application.StartupPath, "launcher.ini"); } }

        public static Config Load()
        {
            Config c = new Config();
            if (File.Exists(FilePath))
            {
                foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string k = line.Substring(0, i).Trim();
                    string v = line.Substring(i + 1).Trim();
                    if (k == "ServerDir") c.ServerDir = v;
                    else if (k == "JavaPath") c.JavaPath = v;
                    else if (k == "MemoryGb") { int m; if (int.TryParse(v, out m) && m > 0) c.MemoryGb = m; }
                    else if (k == "MinecraftLauncher") c.MinecraftLauncher = v;
                }
            }
            if (c.ServerDir == "" || !File.Exists(Path.Combine(c.ServerDir, "folia.jar"))) c.ServerDir = GuessServerDir();
            if (c.JavaPath == "" || !File.Exists(c.JavaPath)) c.JavaPath = GuessJava();
            if (c.MinecraftLauncher == "" || !File.Exists(c.MinecraftLauncher)) c.MinecraftLauncher = GuessMinecraftLauncher();
            return c;
        }

        public void Save()
        {
            File.WriteAllLines(FilePath, new string[] {
                "# Servidor Mine - configuracao do launcher",
                "ServerDir=" + ServerDir,
                "JavaPath=" + JavaPath,
                "MemoryGb=" + MemoryGb,
                "MinecraftLauncher=" + MinecraftLauncher
            }, new UTF8Encoding(false));
        }

        // tools\launcher\ServidorMine.exe -> ..\..\run\<pasta com folia.jar>, preferindo teste-26.3
        static string GuessServerDir()
        {
            try
            {
                string run = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "run"));
                string preferred = Path.Combine(run, "teste-26.3");
                if (File.Exists(Path.Combine(preferred, "folia.jar"))) return preferred;
                if (Directory.Exists(run))
                {
                    foreach (string d in Directory.GetDirectories(run))
                        if (File.Exists(Path.Combine(d, "folia.jar"))) return d;
                }
            }
            catch (Exception) { }
            return "";
        }

        // Folia 26.x precisa de Java 25
        static string GuessJava()
        {
            foreach (string root in new string[] { @"C:\Program Files\Eclipse Adoptium", @"C:\Program Files\Java", @"C:\Program Files\Microsoft" })
            {
                if (!Directory.Exists(root)) continue;
                foreach (string d in Directory.GetDirectories(root).OrderByDescending(x => x))
                {
                    string name = Path.GetFileName(d).ToLowerInvariant();
                    string exe = Path.Combine(d, @"bin\java.exe");
                    if (File.Exists(exe) && (name.StartsWith("jdk-25") || name.StartsWith("jre-25") || name.StartsWith("jdk-26"))) return exe;
                }
            }
            return "java";
        }

        static string GuessMinecraftLauncher()
        {
            string[] cands = {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Minecraft Launcher\MinecraftLauncher.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Minecraft Launcher\MinecraftLauncher.exe"),
                @"C:\XboxGames\Minecraft Launcher\Content\Minecraft.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @"curseforge\minecraft\Install\minecraft.exe")
            };
            foreach (string c in cands) if (File.Exists(c)) return c;
            return "";
        }
    }

    class LauncherForm : Form
    {
        Config config;
        Process server;
        bool stopRequested;
        bool restartAfterStop;
        bool closeAfterStop;
        bool online;
        readonly ConcurrentQueue<string> pending = new ConcurrentQueue<string>();
        readonly SortedSet<string> players = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        static readonly Regex Ansi = new Regex(@"\x1B\[[0-9;]*[A-Za-z]");
        static readonly Regex Joined = new Regex(@"\]: (\w{2,16}) joined the game");
        static readonly Regex LeftRx = new Regex(@"\]: (\w{2,16}) left the game");

        TitlePanel title;
        ShadowLabel playersLabel, addressLabel, pathLabel;
        McButton btnStart, btnStop, btnRestart, btnBackup, btnFolder, btnPlay, btnSettings;
        RichTextBox console;
        TextBox command;
        System.Windows.Forms.Timer uiTimer;

        // cores do chat do Minecraft (§)
        public static readonly Color McWhite = Color.FromArgb(255, 255, 255);
        public static readonly Color McGray = Color.FromArgb(221, 221, 221);
        public static readonly Color McDarkGray = Color.FromArgb(170, 170, 170);
        public static readonly Color McAqua = Color.FromArgb(85, 255, 255);
        public static readonly Color McGreen = Color.FromArgb(85, 255, 85);
        public static readonly Color McYellow = Color.FromArgb(255, 255, 85);
        public static readonly Color McGold = Color.FromArgb(255, 170, 0);
        public static readonly Color McRed = Color.FromArgb(255, 85, 85);
        public static readonly Color McPurple = Color.FromArgb(255, 85, 255);

        public LauncherForm()
        {
            config = Config.Load();
            Text = "Servidor Mine - Slimefun no Folia";
            Width = 1060; Height = 720; MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            BackgroundImage = Tex.Dirt(4, 0.32f);
            BackgroundImageLayout = ImageLayout.Tile;
            ForeColor = McGray; Font = McFont.Get(10f);
            try { Icon = Icon.FromHandle(Tex.GrassBlock(4).GetHicon()); } catch (Exception) { }

            // topo: título de pedra, frase amarela e sinal de conexão
            title = new TitlePanel { Dock = DockStyle.Top, Height = 118 };

            // botões de pedra
            FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(14, 6, 14, 4), BackColor = Color.Transparent };
            btnStart = MakeButton("Ligar", delegate { StartServer(); });
            btnStop = MakeButton("Desligar", delegate { StopServer(false); });
            btnRestart = MakeButton("Reiniciar", delegate { StopServer(true); });
            btnBackup = MakeButton("Backup", delegate { Backup(); });
            btnFolder = MakeButton("Abrir pasta", delegate { OpenFolder(); });
            btnPlay = MakeButton("Jogar", delegate { Play(); });
            btnSettings = MakeButton("Configurar", delegate { Settings(); });
            btnPlay.Accent = McGreen;
            bar.Controls.AddRange(new Control[] { btnStart, btnStop, btnRestart, btnBackup, btnFolder, btnPlay, btnSettings });

            // rodapé: comando (como o chat do jogo), endereço, jogadores, pasta
            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 86, Padding = new Padding(14, 6, 14, 6), BackColor = Color.Transparent };
            Panel cmdFrame = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Black, Padding = new Padding(2) };
            command = new TextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 20, 20), ForeColor = McWhite, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 12f) };
            command.KeyDown += OnCommandKey;
            cmdFrame.Controls.Add(command);
            addressLabel = new ShadowLabel { Location = new Point(14, 40), ForeColor = McYellow };
            playersLabel = new ShadowLabel { Location = new Point(14, 62), ForeColor = McGray };
            pathLabel = new ShadowLabel { ForeColor = McDarkGray, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            bottom.Controls.Add(addressLabel); bottom.Controls.Add(playersLabel); bottom.Controls.Add(pathLabel); bottom.Controls.Add(cmdFrame);
            bottom.Resize += delegate { pathLabel.Location = new Point(bottom.Width - pathLabel.Width - 16, 62); };

            // console: caixa preta com borda, como o chat/menus do jogo
            console = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.FromArgb(12, 12, 12), ForeColor = McGray, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10f), WordWrap = false };
            Panel consoleFrame = new Panel { Dock = DockStyle.Fill, BackColor = Color.Black, Padding = new Padding(3) };
            consoleFrame.Controls.Add(console);
            Panel consoleHolder = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 6, 16, 4), BackColor = Color.Transparent };
            consoleHolder.Controls.Add(consoleFrame);

            Controls.Add(consoleHolder); Controls.Add(bottom); Controls.Add(bar); Controls.Add(title);

            uiTimer = new System.Windows.Forms.Timer { Interval = 150 };
            uiTimer.Tick += delegate { FlushConsole(); };
            uiTimer.Start();

            FormClosing += OnClosing;
            Shown += delegate
            {
                Log("Bem-vindo ao Servidor Mine! Clique em Ligar para iniciar o servidor.", McAqua);
                Log("Comandos do console vão na caixa de baixo (Enter envia), como no chat do jogo.", McDarkGray);
                if (config.ServerDir == "") Log("Pasta do servidor não encontrada: clique em Configurar e escolha a pasta que tem o folia.jar.", McGold);
                UpdateUi();
            };
        }

        McButton MakeButton(string text, EventHandler click)
        {
            McButton b = new McButton { Text = text, Width = 130, Height = 40, Margin = new Padding(3) };
            b.Click += click;
            return b;
        }

        bool Running { get { return server != null && !server.HasExited; } }

        int ServerPort()
        {
            try
            {
                string props = Path.Combine(config.ServerDir, "server.properties");
                if (File.Exists(props))
                    foreach (string l in File.ReadAllLines(props))
                        if (l.StartsWith("server-port="))
                        {
                            int p; if (int.TryParse(l.Substring(12).Trim(), out p)) return p;
                        }
            }
            catch (Exception) { }
            return 25565;
        }

        static bool PortInUse(int port)
        {
            return IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(e => e.Port == port);
        }

        void StartServer()
        {
            if (Running) return;
            if (config.ServerDir == "" || !File.Exists(Path.Combine(config.ServerDir, "folia.jar")))
            {
                MessageBox.Show("Não achei o folia.jar. Clique em Configurar e escolha a pasta do servidor.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int port = ServerPort();
            if (PortInUse(port))
            {
                MessageBox.Show("Já tem algo usando a porta " + port + ".\n\nProvavelmente o servidor já está aberto em outra janela. Feche ele (digite stop naquela janela) e tente de novo.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = config.JavaPath,
                Arguments = "-Xms" + config.MemoryGb + "G -Xmx" + config.MemoryGb + "G -Dfile.encoding=UTF-8 -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8 -jar folia.jar --nogui",
                WorkingDirectory = config.ServerDir,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = new UTF8Encoding(false),
                StandardErrorEncoding = new UTF8Encoding(false)
            };
            try
            {
                server = new Process { StartInfo = psi, EnableRaisingEvents = true };
                server.OutputDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) pending.Enqueue(e.Data); };
                server.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) pending.Enqueue(e.Data); };
                server.Exited += delegate { pending.Enqueue("\u0001EXIT"); };
                server.Start();
                server.BeginOutputReadLine();
                server.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                server = null;
                MessageBox.Show("Não consegui iniciar o Java:\n" + ex.Message + "\n\nConfira o caminho do Java em Configurar (o Folia 26.3 precisa de Java 25).", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            stopRequested = false; online = false; players.Clear();
            console.Clear();
            Log("Ligando o servidor (" + config.MemoryGb + " GB de memória)...", McAqua);
            UpdateUi();
        }

        void StopServer(bool restart)
        {
            if (!Running) return;
            stopRequested = true;
            restartAfterStop = restart;
            Log(restart ? "Reiniciando: salvando e desligando..." : "Desligando: salvando o mundo...", McGold);
            Send("stop");
            ThreadPool.QueueUserWorkItem(delegate
            {
                Process p = server;
                if (p != null && !p.WaitForExit(120000))
                {
                    pending.Enqueue("\u0001SLOW");
                }
            });
            UpdateUi();
        }

        void Send(string cmd)
        {
            if (!Running) return;
            try { server.StandardInput.WriteLine(cmd); server.StandardInput.Flush(); }
            catch (Exception ex) { Log("Erro ao enviar comando: " + ex.Message, McRed); }
        }

        void OnCommandKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string cmd = command.Text.Trim();
            if (cmd.StartsWith("/")) cmd = cmd.Substring(1);
            if (cmd == "") return;
            if (!Running) { Log("O servidor está desligado.", McGold); return; }
            Log("> " + cmd, McAqua);
            if (cmd == "stop") { StopServer(false); } else { Send(cmd); }
            command.Clear();
        }

        void FlushConsole()
        {
            string line;
            int n = 0;
            while (n < 400 && pending.TryDequeue(out line))
            {
                n++;
                if (line == "\u0001EXIT") { OnServerExit(); continue; }
                if (line == "\u0001SLOW")
                {
                    if (Running && MessageBox.Show("O servidor não desligou em 2 minutos. Forçar o fechamento? (pode perder o que não foi salvo)", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        try { server.Kill(); } catch (Exception) { }
                    }
                    continue;
                }
                line = Ansi.Replace(line, "");
                Color color = McGray;
                if (line.Contains("ERROR") || line.Contains("Exception")) color = McRed;
                else if (line.Contains("WARN")) color = McYellow;
                else if (line.Contains("Done (")) { color = McGreen; online = true; UpdateUi(); }

                Match m = Joined.Match(line);
                if (m.Success) { players.Add(m.Groups[1].Value); color = McGreen; UpdateUi(); }
                m = LeftRx.Match(line);
                if (m.Success) { players.Remove(m.Groups[1].Value); UpdateUi(); }
                Log(line, color);
            }
        }

        void OnServerExit()
        {
            int code = 0;
            try { code = server.ExitCode; } catch (Exception) { }
            bool expected = stopRequested;
            server = null; online = false; players.Clear();
            Log(expected ? "Servidor desligado." : "O servidor fechou sozinho (código " + code + "). Veja as mensagens acima ou logs\\latest.log.", expected ? McAqua : McRed);
            UpdateUi();
            if (closeAfterStop) { closeAfterStop = false; Close(); return; }
            if (restartAfterStop) { restartAfterStop = false; StartServer(); }
        }

        void Log(string text, Color color)
        {
            if (console.TextLength > 400000)
            {
                console.Select(0, console.TextLength / 2);
                console.SelectedText = "";
            }
            console.SelectionStart = console.TextLength;
            console.SelectionLength = 0;
            console.SelectionColor = color;
            console.AppendText(text + "\n");
            console.ScrollToCaret();
        }

        void UpdateUi()
        {
            bool running = Running;
            if (!running) title.SetStatus("Desligado", McDarkGray, 0, false);
            else if (stopRequested) title.SetStatus("Desligando...", McGold, 2, true);
            else if (!online) title.SetStatus("Ligando...", McYellow, 3, true);
            else title.SetStatus("Online", McGreen, 5, false);

            btnStart.Enabled = !running;
            btnStop.Enabled = running && !stopRequested;
            btnRestart.Enabled = running && !stopRequested;
            btnBackup.Enabled = !running;
            btnSettings.Enabled = !running;

            int port = ServerPort();
            addressLabel.Text = "Entrar no servidor:  neste PC → localhost" + (port == 25565 ? "" : ":" + port) + "     na mesma rede → " + LocalIp() + (port == 25565 ? "" : ":" + port);
            playersLabel.Text = players.Count == 0 ? "Jogadores online: nenhum" : "Jogadores online (" + players.Count + "): " + string.Join(", ", players);
            pathLabel.Text = config.ServerDir == "" ? "(pasta do servidor não configurada)" : config.ServerDir;
            if (pathLabel.Parent != null) pathLabel.Location = new Point(pathLabel.Parent.Width - pathLabel.Width - 16, 62);
        }

        static string LocalIp()
        {
            try
            {
                foreach (IPAddress a in Dns.GetHostAddresses(Dns.GetHostName()))
                    if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)) return a.ToString();
            }
            catch (Exception) { }
            return "?";
        }

        void Backup()
        {
            if (Running) { MessageBox.Show("Desligue o servidor antes do backup (assim nada fica pela metade).", Text); return; }
            if (config.ServerDir == "") return;
            string dir = config.ServerDir;
            string backups = Path.Combine(dir, "backups");
            string zip = Path.Combine(backups, "backup-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".zip");
            btnBackup.Enabled = false; btnStart.Enabled = false;
            Log("Fazendo backup em " + zip + " ...", McAqua);
            ThreadPool.QueueUserWorkItem(delegate
            {
                string result;
                try
                {
                    Directory.CreateDirectory(backups);
                    string[] parts = { "world", "world_nether", "world_the_end", "data-storage", "plugins" };
                    using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create))
                    {
                        foreach (string part in parts)
                        {
                            string root = Path.Combine(dir, part);
                            if (!Directory.Exists(root)) continue;
                            foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
                            {
                                if (file.EndsWith("session.lock")) continue;
                                string rel = file.Substring(dir.Length + 1).Replace('\\', '/');
                                archive.CreateEntryFromFile(file, rel, CompressionLevel.Fastest);
                            }
                        }
                        foreach (string f in new string[] { "server.properties", "ops.json", "whitelist.json", "banned-players.json", "bukkit.yml", "spigot.yml" })
                        {
                            string p = Path.Combine(dir, f);
                            if (File.Exists(p)) archive.CreateEntryFromFile(p, f, CompressionLevel.Fastest);
                        }
                    }
                    // mantém só os 10 mais novos
                    foreach (FileInfo old in new DirectoryInfo(backups).GetFiles("backup-*.zip").OrderByDescending(f => f.Name).Skip(10)) old.Delete();
                    result = "Backup pronto: " + Path.GetFileName(zip) + " (" + (new FileInfo(zip).Length / 1024 / 1024) + " MB). Ficam guardados os 10 mais novos.";
                }
                catch (Exception ex) { result = "\u0002Backup falhou: " + ex.Message; }
                BeginInvoke((MethodInvoker)delegate
                {
                    bool fail = result.StartsWith("\u0002");
                    Log(fail ? result.Substring(1) : result, fail ? McRed : McGreen);
                    UpdateUi();
                });
            });
        }

        void OpenFolder()
        {
            if (config.ServerDir != "" && Directory.Exists(config.ServerDir)) Process.Start("explorer.exe", "\"" + config.ServerDir + "\"");
        }

        void Play()
        {
            string exe = config.MinecraftLauncher;
            if (exe == "" || !File.Exists(exe))
            {
                MessageBox.Show("Não achei o Minecraft Launcher. Clique em Configurar e escolha o executável dele.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe) };
                // o launcher do CurseForge guarda as coisas na pasta dele; apontar para a .minecraft, onde está o perfil do servidor
                string mc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft");
                if (exe.ToLowerInvariant().Contains("curseforge") && Directory.Exists(mc)) psi.Arguments = "--workDir \"" + mc + "\"";
                Process.Start(psi);
                Log("Abrindo o Minecraft. No launcher escolha a instalação \"Slimefun Folia 26.3\" e entre em Multijogador → servidor localhost.", McPurple);
            }
            catch (Exception ex) { MessageBox.Show("Não consegui abrir o Minecraft:\n" + ex.Message, Text); }
        }

        void Settings()
        {
            using (Form f = new Form { Text = "Configurar", Width = 640, Height = 300, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, BackColor = Color.FromArgb(40, 30, 22), BackgroundImage = Tex.Dirt(4, 0.3f), ForeColor = McGray, Font = Font })
            {
                TextBox tDir = AddRow(f, "Pasta do servidor (tem o folia.jar):", config.ServerDir, 10, true, false);
                TextBox tJava = AddRow(f, "Java 25 (java.exe):", config.JavaPath, 70, false, true);
                TextBox tMc = AddRow(f, "Minecraft Launcher (.exe):", config.MinecraftLauncher, 130, false, true);
                Label lm = new Label { Text = "Memória do servidor (GB):", Location = new Point(12, 192), AutoSize = true, BackColor = Color.Transparent };
                NumericUpDown mem = new NumericUpDown { Minimum = 2, Maximum = 32, Value = Math.Max(2, Math.Min(32, config.MemoryGb)), Location = new Point(190, 189), Width = 60 };
                McButton ok = new McButton { Text = "Salvar", Location = new Point(500, 216), Width = 110, Height = 36 };
                ok.Click += delegate { f.DialogResult = DialogResult.OK; f.Close(); };
                f.Controls.AddRange(new Control[] { lm, mem, ok });
                
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    config.ServerDir = tDir.Text.Trim();
                    config.JavaPath = tJava.Text.Trim();
                    config.MinecraftLauncher = tMc.Text.Trim();
                    config.MemoryGb = (int)mem.Value;
                    config.Save();
                    Log("Configuração salva.", McAqua);
                    UpdateUi();
                }
            }
        }

        TextBox AddRow(Form f, string label, string value, int y, bool folder, bool file)
        {
            Label l = new Label { Text = label, Location = new Point(12, y), AutoSize = true, BackColor = Color.Transparent };
            TextBox t = new TextBox { Text = value, Location = new Point(12, y + 22), Width = 510, BackColor = Color.FromArgb(20, 20, 20), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            McButton b = new McButton { Text = "Procurar", Location = new Point(528, y + 18), Width = 86, Height = 28 };
            b.Click += delegate
            {
                if (folder)
                {
                    using (FolderBrowserDialog d = new FolderBrowserDialog { SelectedPath = t.Text })
                        if (d.ShowDialog() == DialogResult.OK) t.Text = d.SelectedPath;
                }
                else
                {
                    using (OpenFileDialog d = new OpenFileDialog { Filter = "Programas (*.exe)|*.exe", FileName = t.Text })
                        if (d.ShowDialog() == DialogResult.OK) t.Text = d.FileName;
                }
            };
            f.Controls.AddRange(new Control[] { l, t, b });
            return t;
        }

        void OnClosing(object sender, FormClosingEventArgs e)
        {
            if (!Running) return;
            if (closeAfterStop) { e.Cancel = true; return; }
            DialogResult r = MessageBox.Show("O servidor está ligado. Desligar (salvando o mundo) e fechar o launcher?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            e.Cancel = true;
            if (r == DialogResult.Yes)
            {
                closeAfterStop = true;
                StopServer(false);
            }
        }
    }
    /// <summary>Texturas 16x16 desenhadas por código (sem arquivos de imagem), ampliadas pixel a pixel.</summary>
    static class Tex
    {
        static Bitmap Noise(int scale, int seed, Color[] palette, float darken)
        {
            Random rnd = new Random(seed);
            Bitmap bmp = new Bitmap(16 * scale, 16 * scale);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 16; x++)
                    {
                        Color c = palette[rnd.Next(palette.Length)];
                        c = Color.FromArgb((int)(c.R * (1 - darken)), (int)(c.G * (1 - darken)), (int)(c.B * (1 - darken)));
                        using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, x * scale, y * scale, scale, scale);
                    }
            }
            return bmp;
        }

        static readonly Color[] DirtPalette = {
            Color.FromArgb(134, 96, 67), Color.FromArgb(121, 85, 58), Color.FromArgb(150, 108, 74),
            Color.FromArgb(89, 61, 41), Color.FromArgb(115, 83, 59), Color.FromArgb(185, 133, 92)
        };
        static readonly Color[] StonePalette = {
            Color.FromArgb(127, 127, 127), Color.FromArgb(116, 116, 116), Color.FromArgb(143, 143, 143),
            Color.FromArgb(104, 104, 104), Color.FromArgb(136, 136, 136), Color.FromArgb(120, 120, 120)
        };
        static readonly Color[] GrassPalette = {
            Color.FromArgb(89, 166, 48), Color.FromArgb(106, 178, 61), Color.FromArgb(74, 140, 40), Color.FromArgb(121, 192, 72)
        };

        // fundo dos menus do jogo: terra escurecida
        public static Bitmap Dirt(int scale, float darken) { return Noise(scale, 7, DirtPalette, darken); }
        public static Bitmap Stone(int scale) { return Noise(scale, 3, StonePalette, 0f); }

        public static Bitmap GrassBlock(int scale)
        {
            Bitmap bmp = Noise(scale, 11, DirtPalette, 0f);
            Random rnd = new Random(5);
            using (Graphics g = Graphics.FromImage(bmp))
                for (int x = 0; x < 16; x++)
                {
                    int depth = 3 + rnd.Next(3);
                    for (int y = 0; y < depth; y++)
                        using (SolidBrush b = new SolidBrush(GrassPalette[rnd.Next(GrassPalette.Length)]))
                            g.FillRectangle(b, x * scale, y * scale, scale, scale);
                }
            return bmp;
        }
    }

    /// <summary>Usa uma fonte "pixelada" de Minecraft se estiver instalada; senão uma fonte forte do Windows.</summary>
    static class McFont
    {
        static string family;
        public static Font Get(float size)
        {
            if (family == null)
            {
                family = "Segoe UI Semibold";
                using (System.Drawing.Text.InstalledFontCollection fonts = new System.Drawing.Text.InstalledFontCollection())
                    foreach (string want in new string[] { "Minecraftia", "Minecraft", "Monocraft", "Minecraft Ten", "Press Start 2P" })
                        if (fonts.Families.Any(f => f.Name.Equals(want, StringComparison.OrdinalIgnoreCase))) { family = want; break; }
            }
            return new Font(family, size, family == "Segoe UI Semibold" ? FontStyle.Bold : FontStyle.Regular);
        }

        // texto com a sombra do Minecraft (cor a 25%, deslocada para baixo/direita)
        public static void DrawShadowed(Graphics g, string text, Font font, Color color, Rectangle rect, TextFormatFlags flags)
        {
            Color shadow = Color.FromArgb(color.R / 4, color.G / 4, color.B / 4);
            Rectangle s = rect; s.Offset(2, 2);
            TextRenderer.DrawText(g, text, font, s, shadow, flags);
            TextRenderer.DrawText(g, text, font, rect, color, flags);
        }
    }

    /// <summary>Botão no estilo do Minecraft: pedra, borda preta, relevo; ao passar o mouse a borda e o texto acendem.</summary>
    class McButton : Control
    {
        static Bitmap stone;
        bool hover, down;
        public Color Accent = Color.White;

        public McButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = McFont.Get(10.5f);
            Cursor = Cursors.Hand;
            if (stone == null) stone = Tex.Stone(3);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = ClientRectangle;
            g.FillRectangle(Brushes.Black, r);
            Rectangle inner = new Rectangle(2, 2, r.Width - 4, r.Height - 4);
            if (Enabled)
            {
                using (TextureBrush tb = new TextureBrush(stone)) g.FillRectangle(tb, inner);
                if (hover) using (SolidBrush tint = new SolidBrush(Color.FromArgb(70, 120, 140, 255))) g.FillRectangle(tint, inner);
                using (SolidBrush light = new SolidBrush(Color.FromArgb(down ? 30 : 90, 255, 255, 255)))
                {
                    g.FillRectangle(light, inner.X, inner.Y, inner.Width, 2);
                    g.FillRectangle(light, inner.X, inner.Y, 2, inner.Height);
                }
                using (SolidBrush dark = new SolidBrush(Color.FromArgb(down ? 140 : 100, 0, 0, 0)))
                {
                    g.FillRectangle(dark, inner.X, inner.Bottom - 3, inner.Width, 3);
                    g.FillRectangle(dark, inner.Right - 2, inner.Y, 2, inner.Height);
                }
                if (hover) using (Pen p = new Pen(Color.White, 2)) g.DrawRectangle(p, 1, 1, r.Width - 2, r.Height - 2);
            }
            else
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(44, 44, 44))) g.FillRectangle(b, inner);
            }
            Color text = !Enabled ? Color.FromArgb(160, 160, 160) : hover ? Color.FromArgb(255, 255, 160) : Accent;
            Rectangle tr = r; if (down) tr.Offset(1, 1); tr.Offset(0, -1);
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            if (Enabled) McFont.DrawShadowed(g, Text, Font, text, tr, flags);
            else TextRenderer.DrawText(g, Text, Font, tr, text, flags);
        }
    }

    /// <summary>Texto com sombra, transparente sobre o fundo de terra.</summary>
    class ShadowLabel : Control
    {
        public ShadowLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = McFont.Get(10f);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Size s = TextRenderer.MeasureText(Text ?? "", Font);
            Size = new Size(s.Width + 6, s.Height + 4);
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            McFont.DrawShadowed(e.Graphics, Text, Font, ForeColor, new Rectangle(0, 0, Width - 2, Height - 2), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>Topo: "SERVIDOR MINE" com textura de pedra, frase amarela pulsando e sinal de conexão (barrinhas).</summary>
    class TitlePanel : Control
    {
        static Bitmap stone;
        static readonly string[] Splashes = {
            "Slimefun no Folia!", "27 addons!", "Agora com Networks!", "Multithread!", "Feito no Brasil!",
            "Tem até galinha genética!", "Infinity Expansion!", "Bora minerar!"
        };
        readonly string splash;
        readonly System.Windows.Forms.Timer anim;
        double t;
        string statusText = "Desligado";
        Color statusColor = Color.Gray;
        int bars;
        bool blinking;

        public TitlePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            if (stone == null) stone = Tex.Stone(4);
            splash = Splashes[new Random().Next(Splashes.Length)];
            anim = new System.Windows.Forms.Timer { Interval = 60 };
            anim.Tick += delegate { t += 0.06; Invalidate(); };
            anim.Start();
        }

        public void SetStatus(string text, Color color, int signalBars, bool blink)
        {
            statusText = text; statusColor = color; bars = signalBars; blinking = blink;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // faixa de grama no topo
            using (Bitmap grass = Tex.GrassBlock(4))
            using (TextureBrush tb = new TextureBrush(grass))
                g.FillRectangle(tb, 0, 0, Width, 10);
            g.FillRectangle(Brushes.Black, 0, 10, Width, 2);

            // título com letras de pedra e contorno preto
            RectangleF titleBounds;
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                FontFamily fam;
                try { fam = new FontFamily("Arial Black"); } catch (Exception) { fam = FontFamily.GenericSansSerif; }
                path.AddString("SERVIDOR MINE", fam, (int)FontStyle.Bold, 46f, new Point(24, 22), StringFormat.GenericDefault);
                titleBounds = path.GetBounds();
                using (System.Drawing.Drawing2D.Matrix m = new System.Drawing.Drawing2D.Matrix())
                {
                    m.Translate(5, 5);
                    using (System.Drawing.Drawing2D.GraphicsPath shadow = (System.Drawing.Drawing2D.GraphicsPath)path.Clone())
                    {
                        shadow.Transform(m);
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.FillPath(sb, shadow);
                    }
                }
                using (TextureBrush tb = new TextureBrush(stone)) g.FillPath(tb, path);
                using (Pen outline = new Pen(Color.FromArgb(30, 30, 30), 3f)) g.DrawPath(outline, path);
            }

            // subtítulo
            using (Font sub = McFont.Get(10.5f))
                McFont.DrawShadowed(g, "Slimefun + 27 addons  ·  Folia 26.3", sub, Color.FromArgb(221, 221, 221), new Rectangle(28, 84, 500, 24), TextFormatFlags.Left | TextFormatFlags.SingleLine);

            // frase amarela inclinada, pulsando como a da tela inicial do jogo
            float scale = 1f + 0.06f * (float)Math.Abs(Math.Sin(t * 3));
            System.Drawing.Drawing2D.GraphicsState st = g.Save();
            g.TranslateTransform(titleBounds.Right - 10, titleBounds.Bottom - 6);
            g.RotateTransform(-14);
            g.ScaleTransform(scale, scale);
            using (Font sf = McFont.Get(13f))
            {
                Size sz = TextRenderer.MeasureText(splash, sf);
                McFont.DrawShadowed(g, splash, sf, Color.FromArgb(255, 255, 85), new Rectangle(-sz.Width / 2, -sz.Height / 2, sz.Width + 4, sz.Height + 4), TextFormatFlags.Left | TextFormatFlags.SingleLine);
            }
            g.Restore(st);

            // status + sinal de conexão (como na lista de servidores do jogo)
            int x0 = Width - 230;
            bool show = !blinking || Math.Sin(t * 6) > -0.3;
            using (Font f = McFont.Get(13f))
                if (show) McFont.DrawShadowed(g, statusText, f, statusColor, new Rectangle(x0, 40, 170, 30), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            int bx = Width - 52;
            for (int i = 0; i < 5; i++)
            {
                int h = 6 + i * 5;
                Rectangle bar = new Rectangle(bx + i * 7, 66 - h, 5, h);
                g.FillRectangle(Brushes.Black, bar.X + 1, bar.Y + 1, bar.Width, bar.Height);
                Color c = i < bars ? (bars >= 5 ? Color.FromArgb(85, 255, 85) : Color.FromArgb(255, 255, 85)) : Color.FromArgb(70, 70, 70);
                using (SolidBrush b = new SolidBrush(c)) g.FillRectangle(b, bar);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) anim.Dispose();
            base.Dispose(disposing);
        }
    }
}