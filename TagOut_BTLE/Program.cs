using System.Runtime.InteropServices;

namespace TagOut_BTLE
{
    internal class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private void Run()
        {
            AllocConsole();

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        [STAThread]
        static void Main()
        {
            new Program().Run();
        }
    }
}