namespace BlockLauncher.Core.Instances;

/// <summary>Database-facing launch context. Complex domain payloads remain JSON for schema compatibility.</summary>
public sealed record InstanceLaunchContextRecord(
    InstanceRecord Instance,
    ContentSetRecord AppliedContentSet,
    InstanceLinkRecord Link,
    InstanceLaunchOverridesRecord LaunchOverrides);
