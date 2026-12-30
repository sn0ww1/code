namespace BlockLauncher.Core.Instances;

public static class InstanceDefaults
{
    public const string DefaultContentSetName = "Default";
    public const string DefaultUpdateChannel = "release";
    public const string MostRecentLauncherFeatureVersion = "migrated_launch_hooks";

    public static InstanceTabVisibility DefaultVisibleTabs { get; } = new();
}
