using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record VersionFile([property: JsonPropertyName("hashes")] IReadOnlyDictionary<string,string> Hashes,[property: JsonPropertyName("url")] Uri Url,[property: JsonPropertyName("filename")] string Filename,[property: JsonPropertyName("primary")] bool Primary,[property: JsonPropertyName("size")] long Size);