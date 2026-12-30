using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record LoggingConfiguration([property: JsonPropertyName("client")] LoggingClientConfiguration? Client);