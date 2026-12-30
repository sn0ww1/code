namespace BlockLauncher.Core.Instances;

/// <summary>
/// Core link columns from the Theseus instance_links table. Optional values
/// are interpreted according to Kind, matching the upstream Rust link model.
/// </summary>
public sealed record InstanceLinkRecord(
    string InstanceId,
    string Kind,
    string? ModrinthProjectId = null,
    string? ModrinthVersionId = null,
    string? ServerProjectId = null,
    string? ContentProjectId = null,
    string? ContentVersionId = null,
    string? HostingServerId = null,
    string? HostingInstanceIdsJson = null,
    string? HostingActiveInstanceId = null,
    string? SharedInstanceId = null);
