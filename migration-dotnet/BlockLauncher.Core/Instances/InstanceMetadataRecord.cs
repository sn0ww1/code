namespace BlockLauncher.Core.Instances;

/// <summary>Core metadata aggregate returned for an instance.</summary>
public sealed record InstanceMetadataRecord(
    InstanceRecord Instance,
    ContentSetRecord AppliedContentSet,
    InstanceLinkRecord Link,
    IReadOnlyDictionary<string, bool> SyncPreferences,
    InstanceLaunchOverridesRecord? LaunchOverrides,
    IReadOnlyList<string> Groups);
