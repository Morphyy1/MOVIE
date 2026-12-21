using Microsoft.UI.Xaml;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MOVIE.WinUI;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the singleton application object.  This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        var logPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MOVIE_crash.log");
        try { System.IO.File.WriteAllText(logPath, "App ctor started" + Environment.NewLine); } catch { }

        this.UnhandledException += (s, e) =>
        {
            try
            {
                System.IO.File.AppendAllText(logPath,
                    "=== UnhandledException ===" + Environment.NewLine +
                    e.Exception.ToString() + Environment.NewLine +
                    (e.Exception.InnerException?.ToString() ?? "") + Environment.NewLine +
                    e.Exception.StackTrace + Environment.NewLine);
            }
            catch { }
        };

        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            try
            {
                System.IO.File.AppendAllText(logPath,
                    "=== Domain UnhandledException ===" + Environment.NewLine +
                    (e.ExceptionObject?.ToString() ?? "") + Environment.NewLine);
            }
            catch { }
        };

        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            try
            {
                System.IO.File.AppendAllText(logPath,
                    "=== UnobservedTaskException ===" + Environment.NewLine +
                    e.Exception.ToString() + Environment.NewLine);
            }
            catch { }
        };

        try
        {
            this.InitializeComponent();
            try { System.IO.File.AppendAllText(logPath, "InitializeComponent done" + Environment.NewLine); } catch { }
        }
        catch (Exception ex)
        {
            try { System.IO.File.AppendAllText(logPath, "=== Ctor exception ===" + Environment.NewLine + ex.ToString() + Environment.NewLine); } catch { }
            throw;
        }
    }

    protected override MauiApp CreateMauiApp()
    {
        var logPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MOVIE_crash.log");
        try
        {
            System.IO.File.AppendAllText(logPath, "CreateMauiApp started" + Environment.NewLine);
            var app = MauiProgram.CreateMauiApp();
            System.IO.File.AppendAllText(logPath, "CreateMauiApp done" + Environment.NewLine);
            return app;
        }
        catch (Exception ex)
        {
            try { System.IO.File.AppendAllText(logPath, "=== CreateMauiApp exception ===" + Environment.NewLine + ex.ToString() + Environment.NewLine); } catch { }
            throw;
        }
    }
}
