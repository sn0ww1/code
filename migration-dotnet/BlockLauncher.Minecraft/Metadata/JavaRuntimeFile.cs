using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record JavaRuntimeFile([property: JsonPropertyName("type")] string Type,[property: JsonPropertyName("downloads")] JavaRuntimeDownloads? Downloads,[property: JsonPropertyName("executable")] bool? Executable,[property: JsonPropertyName("target")] string? Target);