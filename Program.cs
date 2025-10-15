// Program.cs
using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Для .NET 6/7
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
        
        // Для .NET Framework используйте:
        // Application.EnableVisualStyles();
        // Application.SetCompatibleTextRenderingDefault(false);
        // Application.Run(new MainForm());
    }
}
