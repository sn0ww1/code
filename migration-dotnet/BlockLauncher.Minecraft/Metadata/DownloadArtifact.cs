using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record DownloadArtifact([property: JsonPropertyName("sha1")] string Sha1,[property: JsonPropertyName("size")] long Size,[property: JsonPropertyName("url")] Uri Url,[property: JsonPropertyName("path")] string? Path = null);