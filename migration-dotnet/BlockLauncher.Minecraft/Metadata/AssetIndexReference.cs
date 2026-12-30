using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record AssetIndexReference([property: JsonPropertyName("id")] string Id,[property: JsonPropertyName("sha1")] string Sha1,[property: JsonPropertyName("size")] long Size,[property: JsonPropertyName("totalSize")] long TotalSize,[property: JsonPropertyName("url")] Uri Url);