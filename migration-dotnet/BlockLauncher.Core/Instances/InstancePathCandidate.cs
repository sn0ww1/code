namespace BlockLauncher.Core.Instances;

public sealed record InstancePathCandidate(string RelativePath, string FullPath, bool DirectoryExists, bool DatabasePathExists);
