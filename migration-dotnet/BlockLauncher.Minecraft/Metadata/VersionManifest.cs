using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record VersionManifest([property: JsonPropertyName("latest")] LatestVersions Latest,[property: JsonPropertyName("versions")] IReadOnlyList<VersionEntry> Versions);
public sealed record LatestVersions([property: JsonPropertyName("release")] string Release,[property: JsonPropertyName("snapshot")] string Snapshot);