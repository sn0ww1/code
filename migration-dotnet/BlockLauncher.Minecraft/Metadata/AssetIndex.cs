using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record AssetIndex([property: JsonPropertyName("objects")] IReadOnlyDictionary<string, AssetObject> Objects);