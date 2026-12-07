using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ServidorMine
{
    /// <summary>Configuração salva em launcher.ini, ao lado do .exe (não vai para o git).</summary>
    class Config
    {
        public string ServerDir = "";
        public string JavaPath = "";
        public int MemoryGb = 4;
        public string MinecraftLauncher = "";
        public bool AutoRestart = true;
        public bool BackupOnStop = false;
        public int KeepBackups = 10;
        public bool MinimizeToTray = true;
        public bool Notifications = true;

        static string FilePath { get { return Path.Combine(Application.StartupPath, "launcher.ini"); } }

        public static Config Load()
        {
            Config c = new Config();
            if (File.Exists(FilePath))
            {
                Dictionary<string, string> kv = new Dictionary<string, string>();
                foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    if (line.TrimStart().StartsWith("#")) continue;
                    int i = line.IndexOf('=');
                    if (i > 0) kv[line.Substring(0, i).Trim()] = line.Substring(i + 1).Trim();
                }
                c.ServerDir = Get(kv, "ServerDir", c.ServerDir);
                c.JavaPath = Get(kv, "JavaPath", c.JavaPath);
                c.MinecraftLauncher = Get(kv, "MinecraftLauncher", c.MinecraftLauncher);
                c.MemoryGb = GetInt(kv, "MemoryGb", c.MemoryGb, 1, 64);
                c.KeepBackups = GetInt(kv, "KeepBackups", c.KeepBackups, 1, 100);
                c.AutoRestart = GetBool(kv, "AutoRestart", c.AutoRestart);
                c.BackupOnStop = GetBool(kv, "BackupOnStop", c.BackupOnStop);
                c.MinimizeToTray = GetBool(kv, "MinimizeToTray", c.MinimizeToTray);
                c.Notifications = GetBool(kv, "Notifications", c.Notifications);
            }
            if (c.ServerDir == "" || !File.Exists(Path.Combine(c.ServerDir, "folia.jar"))) c.ServerDir = GuessServerDir();
            if (c.JavaPath == "" || (c.JavaPath != "java" && !File.Exists(c.JavaPath))) c.JavaPath = GuessJava();
            if (c.MinecraftLauncher == "" || !File.Exists(c.MinecraftLauncher)) c.MinecraftLauncher = GuessMinecraftLauncher();
            return c;
        }

        static string Get(Dictionary<string, string> kv, string k, string def) { string v; return kv.TryGetValue(k, out v) ? v : def; }
        static bool GetBool(Dictionary<string, string> kv, string k, bool def) { string v; return kv.TryGetValue(k, out v) ? v.Equals("true", StringComparison.OrdinalIgnoreCase) : def; }
        static int GetInt(Dictionary<string, string> kv, string k, int def, int min, int max)
        {
            string v; int n;
            return kv.TryGetValue(k, out v) && int.TryParse(v, out n) ? Math.Max(min, Math.Min(max, n)) : def;
        }

        public void Save()
        {
            File.WriteAllLines(FilePath, new string[] {
                "# Servidor Mine - configuracao do launcher (gerado pelo programa)",
                "ServerDir=" + ServerDir,
                "JavaPath=" + JavaPath,
                "MemoryGb=" + MemoryGb,
                "MinecraftLauncher=" + MinecraftLauncher,
                "AutoRestart=" + AutoRestart.ToString().ToLowerInvariant(),
                "BackupOnStop=" + BackupOnStop.ToString().ToLowerInvariant(),
                "KeepBackups=" + KeepBackups,
                "MinimizeToTray=" + MinimizeToTray.ToString().ToLowerInvariant(),
                "Notifications=" + Notifications.ToString().ToLowerInvariant()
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
                    foreach (string d in Directory.GetDirectories(run))
                        if (File.Exists(Path.Combine(d, "folia.jar"))) return d;
            }
            catch (Exception) { }
            return "";
        }

        // Folia 26.x precisa de Java 25
        static string GuessJava()
        {
            foreach (string root in new string[] { @"C:\Program Files\Eclipse Adoptium", @"C:\Program Files\Java", @"C:\Program Files\Microsoft", @"C:\Program Files\Zulu" })
            {
                if (!Directory.Exists(root)) continue;
                foreach (string d in Directory.GetDirectories(root).OrderByDescending(x => x))
                {
                    string name = Path.GetFileName(d).ToLowerInvariant();
                    string exe = Path.Combine(d, @"bin\java.exe");
                    if (File.Exists(exe) && (name.Contains("-25") || name.Contains("-26") || name.Contains("25.") || name.Contains("26."))) return exe;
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
}
