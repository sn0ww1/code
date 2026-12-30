using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record VersionArguments([property: JsonPropertyName("game")] IReadOnlyList<ArgumentValue> Game,[property: JsonPropertyName("jvm")] IReadOnlyList<ArgumentValue> Jvm);