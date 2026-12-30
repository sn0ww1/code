using System.Text.Json;
using System.Text.Json.Serialization;
using BlockLauncher.Core.Instances;

namespace BlockLauncher.Storage.Instances;

/// <summary>JSON helpers for launch settings persisted in instance_launch_overrides.overrides.</summary>
public static class InstanceLaunchSettingsJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static InstanceLaunchSettings? Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        string? ReadString(string name) =>
            root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() : null;

        var tabs = root.TryGetProperty("visible_tabs", out var tabElement)
            ? JsonSerializer.Deserialize<InstanceTabVisibility>(tabElement.GetRawText(), Options)
                ?? new InstanceTabVisibility()
            : new InstanceTabVisibility();
        var hooks = root.TryGetProperty("hooks", out var hookElement)
            ? JsonSerializer.Deserialize<InstanceLaunchHooks>(hookElement.GetRawText(), Options)
                ?? new InstanceLaunchHooks()
            : new InstanceLaunchHooks();

        return new InstanceLaunchSettings(
            string.Empty, ReadString("java_path"), null, null, null, null, null,
            hooks, tabs, json);
    }

    public static string Write(InstanceLaunchSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (!string.IsNullOrWhiteSpace(settings.RawOverridesJson))
            return settings.RawOverridesJson;
        return JsonSerializer.Serialize(settings, Options);
    }
}
