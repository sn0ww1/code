using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectGalleryImage([property: JsonPropertyName("url")] Uri Url,[property: JsonPropertyName("title")] string? Title,[property: JsonPropertyName("description")] string? Description,[property: JsonPropertyName("featured")] bool Featured);