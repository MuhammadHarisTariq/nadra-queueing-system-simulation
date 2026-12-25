// =====================================================================
// Program.cs
// ---------------------------------------------------------------------
// The STARTING POINT of the app. When you double-click the .exe, this
// is the first code that runs. It only opens the main window
// (MainForm.cs). Everything else happens inside that window.
// =====================================================================

using System.Windows.Forms;

namespace QueueingSimulation;

public static class Program
{
    // [STAThread] is required by Windows for any program with windows
    [STAThread]
    public static void Main()
    {
        // Standard Windows settings: modern look, sharp text on high-resolution screens
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        // Open the main window. The program ends when this window is closed.
        Application.Run(new MainForm());
    }
}
