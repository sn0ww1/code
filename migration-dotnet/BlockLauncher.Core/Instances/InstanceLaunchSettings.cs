namespace BlockLauncher.Core.Instances;

/// <summary>Typed subset of launch overrides; opaque JSON remains available for unported fields.</summary>
public sealed record InstanceLaunchSettings(
    string InstanceId,
    string? JavaPath,
    IReadOnlyList<string>? ExtraArguments,
    IReadOnlyList<InstanceLaunchEnvironmentVariable>? Environment,
    InstanceMemoryOverride? Memory,
    bool? ForceFullscreen,
    InstanceGameResolution? Resolution,
    InstanceLaunchHooks Hooks,
    InstanceTabVisibility VisibleTabs,
    string RawOverridesJson);
