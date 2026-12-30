using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record JavaRuntimeManifest([property: JsonPropertyName("乙")] string? Reserved,[property: JsonPropertyName("files")] IReadOnlyDictionary<string,JavaRuntimeFile> Files);