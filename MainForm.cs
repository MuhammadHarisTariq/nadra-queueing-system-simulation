// =====================================================================
// MainForm.cs
// ---------------------------------------------------------------------
// The app's WINDOW.
//
// It holds ONE control, a "BlazorWebView", that fills the whole window.
// The BlazorWebView shows our Razor pages (Index.razor, Simulator.razor)
// exactly like a browser would, but inside our own window:
//
//      wwwroot/index.html  ->  the outer HTML shell (styles, fonts)
//      Routes.razor        ->  picks which page to show inside <div id="app">
//
// Nothing else in the project needs to know that it is a desktop app.
// =====================================================================

using System.Drawing;
using System.Windows.Forms;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace QueueingSimulation;

public class MainForm : Form
{
    public MainForm()
    {
        // ---------- STEP 1: the window itself ----------
        Text = "Queueing Simulation";                    // title bar text
        Size = new Size(1280, 860);                      // size when not maximized
        MinimumSize = new Size(900, 600);                // can't be made smaller than this
        StartPosition = FormStartPosition.CenterScreen;  // open in the middle of the screen
        WindowState = FormWindowState.Maximized;         // open full screen

        // ---------- STEP 2: the services our pages need ----------
        // (the same job Program.cs did in the web version)
        ServiceCollection services = new ServiceCollection();
        services.AddWindowsFormsBlazorWebView();

#if DEBUG
        // While developing: right-click > Inspect opens the developer tools (F12)
        services.AddBlazorWebViewDeveloperTools();
#endif

        // ---------- STEP 3: the control that shows our pages ----------
        BlazorWebView view = new BlazorWebView();
        view.Dock = DockStyle.Fill;                        // fill the whole window
        view.HostPage = "wwwroot\\index.html";             // the outer HTML shell
        view.Services = services.BuildServiceProvider();

        // Show Routes.razor inside <div id="app"> of index.html
        view.RootComponents.Add<Routes>("#app");

        // Put the control in the window
        Controls.Add(view);
    }
}
