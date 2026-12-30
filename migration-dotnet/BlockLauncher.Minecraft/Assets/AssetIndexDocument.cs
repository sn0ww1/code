using BlockLauncher.Minecraft.Metadata;
namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetIndexDocument(string Id,bool Virtual,bool MapToResources,IReadOnlyDictionary<string,AssetObject> Objects);