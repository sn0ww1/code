using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record RuleOperatingSystem([property: JsonPropertyName("name")] string? Name,[property: JsonPropertyName("arch")] string? Architecture,[property: JsonPropertyName("version")] string? Version);