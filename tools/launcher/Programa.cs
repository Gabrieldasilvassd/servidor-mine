// Servidor Mine - launcher do servidor Slimefun no Folia (Windows).
// Compila com o csc do .NET Framework 4 que vem no Windows (C# 5): veja compilar.ps1.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ServidorMine
{
    static class Programa
    {
        public const string Versao = "2.0";
        public const string Titulo = "Servidor Mine";

        [STAThread]
        static void Main()
        {
            // nitidez em telas com escala (125%, 150%...)
            try { Native.SetProcessDPIAware(); } catch (Exception) { }

            // uma janela só: se já estiver aberto, traz para a frente
            bool novo;
            using (Mutex mutex = new Mutex(true, "ServidorMine-" + Application.ExecutablePath.ToLowerInvariant().GetHashCode(), out novo))
            {
                if (!novo)
                {
                    TrazerParaFrente();
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.ThreadException += delegate(object s, ThreadExceptionEventArgs e) { Erro(e.Exception); };
                AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e) { Erro(e.ExceptionObject as Exception); };
                Application.Run(new LauncherForm());
            }
        }

        static void TrazerParaFrente()
        {
            Process eu = Process.GetCurrentProcess();
            foreach (Process p in Process.GetProcessesByName(eu.ProcessName))
            {
                if (p.Id == eu.Id) continue;
                IntPtr h = p.MainWindowHandle;
                if (h == IntPtr.Zero)
                {
                    // escondido na bandeja: avisa pela janela-mensagem
                    Native.PostMessage((IntPtr)0xFFFF, Native.WM_MOSTRAR, IntPtr.Zero, IntPtr.Zero);
                    return;
                }
                Native.ShowWindow(h, 9 /* SW_RESTORE */);
                Native.SetForegroundWindow(h);
                return;
            }
        }

        static void Erro(Exception ex)
        {
            if (ex == null) return;
            try
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath, "launcher-erros.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + ex + Environment.NewLine);
            }
            catch (Exception) { }
            MessageBox.Show("Aconteceu um erro inesperado no launcher:\n\n" + ex.Message + "\n\nDetalhes em launcher-erros.log (ao lado do .exe).",
                Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static class Native
    {
        public static readonly int WM_MOSTRAR = RegisterWindowMessage("ServidorMine.Mostrar");

        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int RegisterWindowMessage(string message);
    }
}
