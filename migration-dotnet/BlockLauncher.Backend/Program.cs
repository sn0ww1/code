using System.Reflection;
using BlockLauncher.Backend.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("LauncherFrontend", policy =>
        policy.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(origin =>
            origin.StartsWith("http://localhost", StringComparison.OrdinalIgnoreCase) ||
            origin.StartsWith("https://localhost", StringComparison.OrdinalIgnoreCase) ||
            origin.StartsWith("http://tauri.localhost", StringComparison.OrdinalIgnoreCase)));
});

var app = builder.Build();
app.UseCors("LauncherFrontend");

var version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "0.1.0";
var channel = builder.Configuration["Launcher:Channel"] ?? "stable";

app.MapGet("/", () => Results.Ok(new
{
    name = "BlockLauncher Backend",
    version,
    status = "running"
}));

app.MapGet("/health", () =>
{
    var status = new ApiHealthStatus(
        "healthy",
        version,
        DateTimeOffset.UtcNow,
        new Dictionary<string, string> { ["api"] = "healthy" });
    return Results.Ok(status);
});

app.MapGet("/api/v1/health", () =>
{
    var status = new ApiHealthStatus(
        "healthy",
        version,
        DateTimeOffset.UtcNow,
        new Dictionary<string, string> { ["api"] = "healthy" });
    return Results.Ok(new ApiResponse<ApiHealthStatus>(status));
});

app.MapGet("/api/v1/features", () =>
{
    var configured = builder.Configuration.GetSection("Launcher:Features");
    var flags = new BackendFeatureFlags(
        configured.GetValue("InstanceSharing", false),
        configured.GetValue("ContentSync", false),
        configured.GetValue("NewsFeed", false),
        configured.GetValue("AutomaticUpdates", true));
    return Results.Ok(new ApiResponse<BackendFeatureFlags>(flags));
});

app.MapGet("/api/v1/version", () => Results.Ok(new ApiResponse<object>(new
{
    version,
    channel,
    runtime = Environment.Version.ToString()
})));

app.MapGet("/api/v1/releases/latest", () =>
    Results.NotFound(new ApiProblem(
        "about:blank",
        "Release feed is not configured",
        StatusCodes.Status404NotFound,
        "No release feed is configured for this backend.",
        null)));

app.MapGet("/api/v1/updates/check", (string? currentVersion) =>
{
    if (string.IsNullOrWhiteSpace(currentVersion))
    {
        return Results.BadRequest(new ApiProblem(
            "about:blank",
            "Missing current version",
            StatusCodes.Status400BadRequest,
            "The currentVersion query parameter is required.",
            null));
    }

    var result = new LauncherUpdateCheck(
        false,
        currentVersion,
        null,
        channel,
        null);
    return Results.Ok(new ApiResponse<LauncherUpdateCheck>(result));
});

app.MapGet("/api/v1/status", () => Results.Ok(new ApiResponse<IReadOnlyList<BackendServiceStatus>>(
    new[] { new BackendServiceStatus("api", true, null, TimeSpan.Zero) })));

app.Run();

public partial class Program { }
