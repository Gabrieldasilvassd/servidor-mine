using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;

namespace ServidorMine
{
    enum Estado { Desligado, Ligando, Online, Desligando }

    /// <summary>
    /// Processo do servidor (java -jar folia.jar). Não mexe na tela: as linhas do console vão para uma fila
    /// que a janela lê no timer dela (thread da interface).
    /// </summary>
    class ServidorProcesso
    {
        public readonly ConcurrentQueue<string> Linhas = new ConcurrentQueue<string>();
        public const string MarcaSaiu = "\u0001SAIU";

        Process proc;
        // escritor próprio: o StandardInput do .NET Framework manda um BOM UTF-8 no primeiro comando e o servidor recusa
        StreamWriter entrada;
        public Estado Estado { get; private set; }
        public bool DesligarPedido { get; private set; }
        public DateTime InicioEm { get; private set; }

        // CPU: tempo de processador entre duas leituras
        TimeSpan cpuAnterior;
        DateTime cpuQuando;

        public bool Rodando { get { return proc != null && !proc.HasExited; } }

        public void Iniciar(Config c)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = c.JavaPath,
                // flags recomendadas (Aikar) para servidores Paper/Folia
                Arguments = "-Xms" + c.MemoryGb + "G -Xmx" + c.MemoryGb + "G -XX:+UseG1GC -XX:+ParallelRefProcEnabled -XX:MaxGCPauseMillis=200 " +
                            "-XX:+UnlockExperimentalVMOptions -XX:+DisableExplicitGC -XX:+AlwaysPreTouch -XX:G1HeapRegionSize=8M " +
                            "-Dfile.encoding=UTF-8 -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8 -jar folia.jar --nogui",
                WorkingDirectory = c.ServerDir,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = new UTF8Encoding(false),
                StandardErrorEncoding = new UTF8Encoding(false)
            };
            // o .NET Framework cria a entrada com Console.InputEncoding e, se for UTF-8, já escreve um BOM no Start()
            try { Console.InputEncoding = new UTF8Encoding(false); } catch (Exception) { }
            proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
            proc.OutputDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) Linhas.Enqueue(e.Data); };
            proc.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e) { if (e.Data != null) Linhas.Enqueue(e.Data); };
            proc.Exited += delegate { Linhas.Enqueue(MarcaSaiu); };
            proc.Start();
            entrada = new StreamWriter(proc.StandardInput.BaseStream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
            // se mesmo assim saiu um BOM, ele vai numa linha vazia e não estraga o primeiro comando de verdade
            if (proc.StandardInput.Encoding.GetPreamble().Length > 0) entrada.WriteLine();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            Estado = Estado.Ligando;
            DesligarPedido = false;
            InicioEm = DateTime.Now;
            cpuAnterior = TimeSpan.Zero;
            cpuQuando = DateTime.Now;
        }

        public void MarcarOnline() { if (Estado == Estado.Ligando) Estado = Estado.Online; }

        public void Desligar()
        {
            if (!Rodando) return;
            DesligarPedido = true;
            Estado = Estado.Desligando;
            Enviar("stop");
        }

        public void Matar() { try { if (Rodando) proc.Kill(); } catch (Exception) { } }

        public bool Enviar(string cmd)
        {
            if (!Rodando) return false;
            try { entrada.WriteLine(cmd); return true; }
            catch (Exception) { return false; }
        }

        /// <summary>Chamado quando o processo saiu; devolve o código de saída.</summary>
        public int Saiu()
        {
            int code = 0;
            try { code = proc.ExitCode; } catch (Exception) { }
            proc = null;
            Estado = Estado.Desligado;
            return code;
        }

        public bool AguardarSaida(int ms)
        {
            Process p = proc;
            return p == null || p.WaitForExit(ms);
        }

        /// <summary>RAM usada (MB) e CPU (% do PC inteiro) desde a última leitura.</summary>
        public void Estatisticas(out long ramMb, out double cpu)
        {
            ramMb = 0; cpu = 0;
            Process p = proc;
            if (p == null) return;
            try
            {
                p.Refresh();
                ramMb = p.WorkingSet64 / 1024 / 1024;
                TimeSpan agoraCpu = p.TotalProcessorTime;
                DateTime agora = DateTime.Now;
                double ms = (agora - cpuQuando).TotalMilliseconds;
                if (ms > 0 && cpuAnterior != TimeSpan.Zero)
                    cpu = (agoraCpu - cpuAnterior).TotalMilliseconds / ms / Environment.ProcessorCount * 100.0;
                cpuAnterior = agoraCpu; cpuQuando = agora;
            }
            catch (Exception) { }
        }

        // ---------- verificações antes de ligar ----------

        public static int Porta(string serverDir)
        {
            try
            {
                string props = Path.Combine(serverDir, "server.properties");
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

        public static bool PortaEmUso(int port)
        {
            return IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(e => e.Port == port);
        }

        /// <summary>Versão principal do Java (25, 21...) ou 0 se não deu para descobrir.</summary>
        public static int VersaoJava(string java)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(java, "-version") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true };
                using (Process p = Process.Start(psi))
                {
                    string txt = p.StandardError.ReadToEnd() + p.StandardOutput.ReadToEnd();
                    p.WaitForExit(10000);
                    Match m = Regex.Match(txt, "version \"(\\d+)(?:\\.(\\d+))?");
                    if (!m.Success) return 0;
                    int major = int.Parse(m.Groups[1].Value);
                    if (major == 1 && m.Groups[2].Success) major = int.Parse(m.Groups[2].Value); // "1.8.0"
                    return major;
                }
            }
            catch (Exception) { return 0; }
        }

        public static bool EulaAceita(string serverDir)
        {
            string f = Path.Combine(serverDir, "eula.txt");
            return File.Exists(f) && File.ReadAllText(f).Contains("eula=true");
        }

        public static void AceitarEula(string serverDir)
        {
            File.WriteAllText(Path.Combine(serverDir, "eula.txt"),
                "# Aceito pelo launcher Servidor Mine em " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " (https://aka.ms/MinecraftEULA)\neula=true\n");
        }
    }

    /// <summary>Backups em zip na pasta backups/ do servidor.</summary>
    static class Backups
    {
        static readonly string[] Pastas = { "world", "world_nether", "world_the_end", "data-storage", "plugins" };
        static readonly string[] Arquivos = { "server.properties", "ops.json", "whitelist.json", "banned-players.json", "banned-ips.json", "bukkit.yml", "spigot.yml" };
        // o que volta ao restaurar (os plugins .jar ficam como estão)
        static readonly string[] PastasRestauradas = { "world", "world_nether", "world_the_end", "data-storage" };

        public static string Pasta(string serverDir) { return Path.Combine(serverDir, "backups"); }

        public static FileInfo[] Listar(string serverDir)
        {
            DirectoryInfo d = new DirectoryInfo(Pasta(serverDir));
            if (!d.Exists) return new FileInfo[0];
            return d.GetFiles("*.zip").OrderByDescending(f => f.LastWriteTime).ToArray();
        }

        public static string Criar(string serverDir, string prefixo, int manter)
        {
            Directory.CreateDirectory(Pasta(serverDir));
            string zip = Path.Combine(Pasta(serverDir), prefixo + "-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".zip");
            using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create))
            {
                foreach (string part in Pastas)
                {
                    string root = Path.Combine(serverDir, part);
                    if (!Directory.Exists(root)) continue;
                    foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
                    {
                        if (file.EndsWith("session.lock")) continue;
                        string rel = file.Substring(serverDir.TrimEnd('\\').Length + 1).Replace('\\', '/');
                        archive.CreateEntryFromFile(file, rel, CompressionLevel.Fastest);
                    }
                }
                foreach (string f in Arquivos)
                {
                    string p = Path.Combine(serverDir, f);
                    if (File.Exists(p)) archive.CreateEntryFromFile(p, f, CompressionLevel.Fastest);
                }
            }
            // apaga os mais velhos (os de segurança, "antes-de-restaurar", também contam)
            foreach (FileInfo old in Listar(serverDir).Skip(manter)) old.Delete();
            return zip;
        }

        /// <summary>Volta mundos e dados do Slimefun ao estado do zip. Faz antes um backup de segurança.</summary>
        public static string Restaurar(string serverDir, string zip, int manter)
        {
            string seguranca = Criar(serverDir, "antes-de-restaurar", manter + 1);
            foreach (string part in PastasRestauradas)
            {
                string d = Path.Combine(serverDir, part);
                if (Directory.Exists(d)) Directory.Delete(d, true);
            }
            using (ZipArchive archive = ZipFile.OpenRead(zip))
            {
                string baseDir = Path.GetFullPath(serverDir).TrimEnd('\\') + "\\";
                foreach (ZipArchiveEntry e in archive.Entries)
                {
                    string top = e.FullName.Split('/')[0];
                    if (!PastasRestauradas.Contains(top) || e.FullName.EndsWith("/")) continue;
                    string dest = Path.GetFullPath(Path.Combine(serverDir, e.FullName));
                    if (!dest.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase)) continue; // zip malformado: não sai da pasta
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    e.ExtractToFile(dest, true);
                }
            }
            return seguranca;
        }
    }
}
