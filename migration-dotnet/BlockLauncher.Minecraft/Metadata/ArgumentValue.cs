using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record ArgumentValue([property: JsonPropertyName("rules")] IReadOnlyList<LibraryRule>? Rules,[property: JsonPropertyName("value")] System.Text.Json.JsonElement Value);