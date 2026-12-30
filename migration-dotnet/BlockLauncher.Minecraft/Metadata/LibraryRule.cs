using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record LibraryRule([property: JsonPropertyName("action")] string Action,[property: JsonPropertyName("os")] RuleOperatingSystem? OperatingSystem,[property: JsonPropertyName("features")] IReadOnlyDictionary<string,bool>? Features);