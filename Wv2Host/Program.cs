using Microsoft.Web.WebView2.WinForms;

namespace Wv2Host;

// Minimal WebView2 host for appium/appium-wincore-driver#179. It sets no
// AdditionalBrowserArguments of its own, so any --remote-debugging-port can only
// come from the WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS environment variable.
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new Form { Text = "Wv2Host", Width = 800, Height = 600 };
        var webView = new WebView2 { Dock = DockStyle.Fill };
        form.Controls.Add(webView);
        form.Load += async (_, _) =>
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.NavigateToString(
                "<html><head><title>repro179</title></head><body><button id='go'>Go</button></body></html>");
        };
        Application.Run(form);
    }
}
