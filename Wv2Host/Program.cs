using System.Security.Principal;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Wv2Host;

// Minimal WebView2 host for appium/appium-wincore-driver#179.
//
//   Wv2Host.exe                      default environment (EnsureCoreWebView2Async())
//   Wv2Host.exe --explicit=<port>    passes --remote-debugging-port=<port> through
//                                    CoreWebView2EnvironmentOptions.AdditionalBrowserArguments
//
// After the WebView is ready it writes what it saw to %WV2_REPORT_DIR%\report-<pid>.txt
// (or next to the exe): elevation, the WEBVIEW2_* variables in its own environment, the
// SDK and runtime versions, and the user data folder WebView2 actually used.
internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        var explicitPort = args.FirstOrDefault(a => a.StartsWith("--explicit="))?.Split('=', 2)[1];

        ApplicationConfiguration.Initialize();
        var form = new Form { Text = "Wv2Host", Width = 800, Height = 600 };
        var webView = new WebView2 { Dock = DockStyle.Fill };
        form.Controls.Add(webView);
        form.Load += async (_, _) =>
        {
            CoreWebView2Environment? env = null;
            if (explicitPort != null)
            {
                var options = new CoreWebView2EnvironmentOptions($"--remote-debugging-port={explicitPort}");
                env = await CoreWebView2Environment.CreateAsync(null, null, options);
            }
            await webView.EnsureCoreWebView2Async(env);
            webView.CoreWebView2.NavigateToString(
                "<html><head><title>repro179</title></head><body><button id='go'>Go</button></body></html>");
            WriteReport(webView.CoreWebView2.Environment, explicitPort);
        };
        Application.Run(form);
    }

    private static void WriteReport(CoreWebView2Environment env, string? explicitPort)
    {
        var principal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
        var lines = new List<string>
        {
            $"pid: {Environment.ProcessId}",
            $"elevated: {principal.IsInRole(WindowsBuiltInRole.Administrator)}",
            $"integrity level: {IntegrityLevel()}",
            $"explicit port option: {explicitPort ?? "(none)"}",
            $"SDK assembly: {typeof(CoreWebView2Environment).Assembly.GetName().Version}",
            $"runtime: {env.BrowserVersionString}",
            $"user data folder used: {env.UserDataFolder}",
        };
        foreach (var name in new[] { "WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS", "WEBVIEW2_USER_DATA_FOLDER" })
        {
            lines.Add($"env {name}: {Environment.GetEnvironmentVariable(name) ?? "(not set)"}");
        }
        var dir = Environment.GetEnvironmentVariable("WV2_REPORT_DIR") ?? AppContext.BaseDirectory;
        File.WriteAllLines(Path.Combine(dir, $"report-{Environment.ProcessId}.txt"), lines);
    }

    // `whoami /groups` runs with this process's token, so its Mandatory Label is ours.
    private static string IntegrityLevel()
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("whoami", "/groups")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = System.Diagnostics.Process.Start(psi)!;
            var output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            var line = output.Split('\n').FirstOrDefault(l => l.StartsWith("Mandatory Label\\"));
            return line?.Split("  ", StringSplitOptions.RemoveEmptyEntries)[0].Trim() ?? "(unknown)";
        }
        catch (Exception ex)
        {
            return $"(error: {ex.Message})";
        }
    }
}
