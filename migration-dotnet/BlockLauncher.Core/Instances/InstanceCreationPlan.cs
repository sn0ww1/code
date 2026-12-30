namespace BlockLauncher.Core.Instances;

public sealed record InstanceCreationPlan(
    InstanceRecord Instance,
    ContentSetRecord ContentSet,
    InstanceLinkRecord Link,
    InstanceLaunchOverridesRecord LaunchOverrides,
    IReadOnlyList<string> InitialGroups);
