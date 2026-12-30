namespace BlockLauncher.Core.Instances;
public sealed record InstanceFilter(string? SearchText,IReadOnlySet<string>? GroupIds,IReadOnlySet<MinecraftLoader>? Loaders,bool? IsFavorite);