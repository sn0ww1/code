namespace BlockLauncher.Core.Instances;

/// <summary>
/// JSON payload persisted in instance_launch_overrides. Keeping the JSON
/// payload intact preserves forward-compatible fields owned by newer clients.
/// </summary>
public sealed record InstanceLaunchOverridesRecord(string InstanceId, string OverridesJson);
