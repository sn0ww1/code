namespace BlockLauncher.Core.Instances;
public sealed record InstanceFilter(string? SearchText,IReadOnlySet<string>? GroupIds,IReadOnlySet<ModLoader>? Loaders,bool? IsFavorite);