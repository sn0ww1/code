using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectLicense([property: JsonPropertyName("id")] string Id,[property: JsonPropertyName("name")] string Name,[property: JsonPropertyName("url")] Uri? Url);