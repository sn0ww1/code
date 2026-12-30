namespace BlockLauncher.Core.Instances;

public sealed record InstanceMetadataSnapshot(
    InstanceRecord Instance,
    ContentSetRecord AppliedContentSet,
    InstanceLinkRecord Link,
    InstanceLaunchOverridesRecord LaunchOverrides,
    IReadOnlyList<string> GroupIds,
    bool Quarantined = false,
    bool LaunchBlocked = false,
    bool ContentLocked = false);
