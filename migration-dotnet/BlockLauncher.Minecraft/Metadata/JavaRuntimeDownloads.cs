using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record JavaRuntimeDownloads([property: JsonPropertyName("raw")] DownloadArtifact? Raw,[property: JsonPropertyName("lzma")] DownloadArtifact? Lzma);