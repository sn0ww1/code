using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record JavaVersionRequirement([property: JsonPropertyName("component")] string Component,[property: JsonPropertyName("majorVersion")] int MajorVersion);