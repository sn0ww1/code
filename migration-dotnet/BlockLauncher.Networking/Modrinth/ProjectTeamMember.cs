using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectTeamMember([property: JsonPropertyName("user")] ProjectUser User,[property: JsonPropertyName("role")] string Role,[property: JsonPropertyName("permissions")] int Permissions);