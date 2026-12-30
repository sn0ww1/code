namespace BlockLauncher.Minecraft.Assets;
public sealed record AssetVirtualizationPlan(string SourceDirectory,string DestinationDirectory,IReadOnlyList<string> Files,bool Copy);