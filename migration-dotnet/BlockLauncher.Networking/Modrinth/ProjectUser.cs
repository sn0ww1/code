using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectUser([property: JsonPropertyName("id")] string Id,[property: JsonPropertyName("username")] string Username,[property: JsonPropertyName("name")] string? Name,[property: JsonPropertyName("avatar_url")] Uri? AvatarUrl);