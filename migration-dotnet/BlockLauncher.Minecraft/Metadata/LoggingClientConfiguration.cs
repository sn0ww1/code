using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record LoggingClientConfiguration([property: JsonPropertyName("argument")] string Argument,[property: JsonPropertyName("file")] DownloadArtifact File,[property: JsonPropertyName("type")] string Type);