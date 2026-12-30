namespace BlockLauncher.Core.Instances;

/// <summary>File metadata stored in the Theseus instance_files table; timestamps are UTC Unix seconds.</summary>
public sealed record InstanceFileRecord(
    string Id,
    string InstanceId,
    string RelativePath,
    string FileName,
    bool Enabled,
    string Sha1,
    long Size,
    bool Missing,
    long AddedAt,
    long ModifiedAt);
