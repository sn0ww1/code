using System.Text.Json.Serialization;
namespace BlockLauncher.Minecraft.Metadata;
public sealed record LibraryDefinition([property: JsonPropertyName("name")] string Name,[property: JsonPropertyName("downloads")] LibraryDownloads? Downloads,[property: JsonPropertyName("rules")] IReadOnlyList<LibraryRule>? Rules,[property: JsonPropertyName("natives")] IReadOnlyDictionary<string,string>? Natives);