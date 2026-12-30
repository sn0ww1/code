using System.Text.Json;
namespace BlockLauncher.Loaders.NeoForge;
public static class NeoForgeInstallProfileValidator { public static void Validate(JsonDocument d){var root=d.RootElement;if(root.ValueKind!=JsonValueKind.Object||!root.TryGetProperty("minecraft",out _)&&!root.TryGetProperty("version",out _))throw new InvalidDataException("Invalid NeoForge install profile.");} }