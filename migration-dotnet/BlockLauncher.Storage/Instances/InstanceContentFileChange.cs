namespace BlockLauncher.Storage.Instances;

public enum InstanceContentFileChangeKind { Added, Updated, Missing }

public sealed record InstanceContentFileChange(
    InstanceContentFileChangeKind Kind,
    string RelativePath,
    string? PreviousSha1,
    string? CurrentSha1);
