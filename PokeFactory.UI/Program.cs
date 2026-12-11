using Avalonia;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PokeFactory.UI;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) {
        Environment.CurrentDirectory = AppContext.BaseDirectory;
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => LogCrash("Unhandled", e.ExceptionObject);
        TaskScheduler.UnobservedTaskException += (_, e) => LogCrash("Unobserved", e.Exception);
    }

    private static void LogCrash(string kind, object? error) =>
    File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "crash.log"), $"{DateTime.Now:T} [{kind}]\n{error}\n\n");

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
