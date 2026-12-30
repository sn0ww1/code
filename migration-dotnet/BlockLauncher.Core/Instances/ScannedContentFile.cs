namespace BlockLauncher.Core.Instances;

/// <summary>Filesystem discovery result; HashCacheKey is a cache identity, not a content hash.</summary>
public sealed record ScannedContentFile(
    string RelativePath,
    string FileName,
    bool Enabled,
    ulong Size,
    string HashCacheKey,
    bool IsSymbolicLink,
    bool HasLinkedParent);
