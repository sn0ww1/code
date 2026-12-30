using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record AssetObject([property: JsonPropertyName("hash")] string Hash,[property: JsonPropertyName("size")] long Size);