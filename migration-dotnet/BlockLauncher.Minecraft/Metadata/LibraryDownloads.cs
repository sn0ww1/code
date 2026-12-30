using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record LibraryDownloads([property: JsonPropertyName("artifact")] DownloadArtifact? Artifact,[property: JsonPropertyName("classifiers")] IReadOnlyDictionary<string,DownloadArtifact>? Classifiers);