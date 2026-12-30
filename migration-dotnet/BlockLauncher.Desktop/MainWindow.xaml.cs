using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace BlockLauncher.Desktop;

public partial class MainWindow : Window
{
    private bool initialized;
    private string? allowedFrontendOrigin;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (initialized)
            return;

        initialized = true;

        try
        {
            await FrontendView.EnsureCoreWebView2Async();
            FrontendView.CoreWebView2.Settings.AreDevToolsEnabled = Debugger.IsAttached;
            FrontendView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = Debugger.IsAttached;
            FrontendView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            FrontendView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            FrontendView.CoreWebView2.NavigationStarting += OnNavigationStarting;

            var frontendUrl = Environment.GetEnvironmentVariable("BLOCKLAUNCHER_FRONTEND_URL");
            if (Uri.TryCreate(frontendUrl, UriKind.Absolute, out var remoteUri) &&
                (remoteUri.Scheme == Uri.UriSchemeHttp || remoteUri.Scheme == Uri.UriSchemeHttps))
            {
                allowedFrontendOrigin = remoteUri.GetLeftPart(UriPartial.Authority);
                FrontendView.CoreWebView2.Navigate(remoteUri.ToString());
                return;
            }

            var indexPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
            if (File.Exists(indexPath))
            {
                FrontendView.Source = new Uri(indexPath);
                return;
            }

            FrontendView.NavigateToString(BuildStartupPage());
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось инициализировать интерфейс BlockLauncher.\n\n{exception.Message}",
                "BlockLauncher",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Close();
        }
    }

    private void OnNavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri))
        {
            e.Cancel = true;
            return;
        }

        var allowed = uri.IsFile ||
                      uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                      uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                      uri.Host.Equals("tauri.localhost", StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(uri.GetLeftPart(UriPartial.Authority), allowedFrontendOrigin, StringComparison.OrdinalIgnoreCase);

        if (!allowed && !uri.Scheme.Equals("about", StringComparison.OrdinalIgnoreCase))
            e.Cancel = true;
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        if (!Uri.TryCreate(e.Source, UriKind.Absolute, out var source))
            return;

        var isTrustedSource = source.IsFile ||
            source.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
            source.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
            source.Host.Equals("tauri.localhost", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(source.GetLeftPart(UriPartial.Authority), allowedFrontendOrigin, StringComparison.OrdinalIgnoreCase);
        if (!isTrustedSource)
            return;

        try
        {
            using var request = JsonDocument.Parse(e.WebMessageAsJson);
            var root = request.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("type", out var typeElement) ||
                typeElement.ValueKind != JsonValueKind.String)
                return;

            var type = typeElement.GetString();
            var id = root.TryGetProperty("id", out var idElement) ? idElement.Clone() : (JsonElement?)null;
            object response = type switch
            {
                "launcher.getVersion" => new
                {
                    id,
                    ok = true,
                    data = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0"
                },
                "launcher.getStatus" => new
                {
                    id,
                    ok = true,
                    data = new { state = "shell-ready", bridge = "read-only" }
                },
                _ => new
                {
                    id,
                    ok = false,
                    error = new { code = "unsupported_command", message = "Команда не поддерживается." }
                }
            };

            FrontendView.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(response));
        }
        catch (JsonException)
        {
            FrontendView.CoreWebView2.PostWebMessageAsJson(
                """{"ok":false,"error":{"code":"invalid_message","message":"Некорректный JSON."}}""");
        }
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        if (FrontendView.CoreWebView2 is not null)
            FrontendView.CoreWebView2.WebMessageReceived -= OnWebMessageReceived;
    }

    private static string BuildStartupPage() => """
        <!doctype html>
        <html lang="ru">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>BlockLauncher</title>
          <style>
            :root { color-scheme: dark; font-family: Segoe UI, sans-serif; }
            body { margin: 0; min-height: 100vh; display: grid; place-items: center; background: #17191f; color: #f3f4f6; }
            main { max-width: 560px; padding: 32px; border: 1px solid #343943; border-radius: 16px; background: #20232b; }
            h1 { margin-top: 0; } p { color: #b7bdc8; line-height: 1.6; }
            code { color: #c4b5fd; }
          </style>
        </head>
        <body><main>
          <h1>BlockLauncher</h1>
          <p>Оконная оболочка C# запущена. Файлы frontend ещё не подключены к этому приложению.</p>
          <p>Чтобы открыть frontend во время разработки, задайте переменную окружения
          <code>BLOCKLAUNCHER_FRONTEND_URL</code> с локальным HTTP(S)-адресом.</p>
        </main></body>
        </html>
        """;
}
