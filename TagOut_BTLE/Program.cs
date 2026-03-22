using System.Runtime.InteropServices;
using TagOut_BTLE.BTLE;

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

            BTLETagListener tagListener = new BTLETagListener();
            tagListener.OnTagFound += (timestamp, tag) =>
            {
                Console.WriteLine(tag.ToString());
            };
            tagListener.Start();

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());

            tagListener.Dispose();
        }

        [STAThread]
        static void Main()
        {
            new Program().Run();
        }
    }
}