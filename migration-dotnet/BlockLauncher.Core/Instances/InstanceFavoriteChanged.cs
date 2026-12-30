namespace BlockLauncher.Core.Instances;
public sealed record InstanceFavoriteChanged(string InstanceId,bool IsFavorite,DateTimeOffset ChangedAt);