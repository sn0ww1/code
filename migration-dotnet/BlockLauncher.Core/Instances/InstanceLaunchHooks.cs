namespace BlockLauncher.Core.Instances;

public sealed record InstanceLaunchHooks(
    string? PreLaunch = null,
    string? Wrapper = null,
    string? PostExit = null);
