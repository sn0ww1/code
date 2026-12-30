using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Modrinth;
public sealed record ProjectDependency([property: JsonPropertyName("version_id")] string? VersionId,[property: JsonPropertyName("project_id")] string? ProjectId,[property: JsonPropertyName("file_name")] string? FileName,[property: JsonPropertyName("dependency_type")] string DependencyType);