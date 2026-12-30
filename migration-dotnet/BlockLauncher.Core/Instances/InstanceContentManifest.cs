namespace BlockLauncher.Core.Instances;

public sealed record InstanceContentManifest(
    string InstanceId,
    string ContentSetId,
    IReadOnlyList<ContentEntryRecord> Entries,
    IReadOnlyList<InstanceFileRecord> Files);
