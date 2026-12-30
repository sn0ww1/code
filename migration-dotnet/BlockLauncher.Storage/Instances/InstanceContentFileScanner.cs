using System.Security.Cryptography;
using System.Text;
using BlockLauncher.Core.Instances;

namespace BlockLauncher.Storage.Instances;

/// <summary>
/// Scans the same top-level project folders as Theseus. It deliberately does not
/// follow directory symlinks recursively; only regular files in known folders are returned.
/// </summary>
public sealed class InstanceContentFileScanner
{
    private static readonly ProjectContentType[] ContentTypes =
    [
        ProjectContentType.Mod,
        ProjectContentType.DataPack,
        ProjectContentType.ResourcePack,
        ProjectContentType.ShaderPack
    ];

    public IReadOnlyList<ScannedContentFile> Scan(string instancesDirectory, string instanceRelativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instancesDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceRelativePath);

        var root = Path.GetFullPath(instancesDirectory);
        if (Path.IsPathRooted(instanceRelativePath))
            throw new InvalidDataException("Instance path must be relative.");

        var instanceDirectory = Path.GetFullPath(Path.Combine(root, instanceRelativePath));
        EnsureContained(root, instanceDirectory);
        if (!Directory.Exists(instanceDirectory))
            throw new DirectoryNotFoundException(instanceDirectory);

        var rootCanonical = ResolveExistingPath(root);
        var instanceCanonical = ResolveExistingPath(instanceDirectory);
        var linkedInstance = !PathEquals(instanceCanonical, Path.GetFullPath(Path.Combine(rootCanonical, instanceRelativePath)));
        var files = new List<ScannedContentFile>();

        foreach (var type in ContentTypes)
        {
            var folder = type.Folder();
            var folderPath = Path.Combine(instanceDirectory, folder);
            if (!Directory.Exists(folderPath))
                continue;

            var folderInfo = new DirectoryInfo(folderPath);
            var hasLinkedParent = linkedInstance || (folderInfo.Attributes & FileAttributes.ReparsePoint) != 0;
            if (hasLinkedParent)
                continue; // Avoid traversing an external linked directory.

            foreach (var file in Directory.EnumerateFiles(folderPath, "*", SearchOption.TopDirectoryOnly))
            {
                var info = new FileInfo(file);
                if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
                    continue;

                var fileName = info.Name;
                if (!IsScannable(type, fileName))
                    continue;

                var relative = $"{folder}/{fileName}";
                var modifiedNs = checked(info.LastWriteTimeUtc.Ticks * 100L);
                var cacheInput = $"{info.Length}\n{modifiedNs}\n{instanceRelativePath}/{relative}";
                var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(cacheInput))).ToLowerInvariant();
                files.Add(new(relative, fileName, !fileName.EndsWith(".disabled", StringComparison.Ordinal),
                    checked((ulong)info.Length), key, false, hasLinkedParent));
            }
        }

        return files.OrderBy(x => x.RelativePath, StringComparer.Ordinal).ToArray();
    }

    private static bool IsScannable(ProjectContentType type, string fileName)
    {
        var effectiveName = fileName.EndsWith(".disabled", StringComparison.Ordinal)
            ? fileName[..^".disabled".Length] : fileName;
        var extension = Path.GetExtension(effectiveName);
        return type switch
        {
            ProjectContentType.Mod => extension.Equals(".jar", StringComparison.OrdinalIgnoreCase),
            ProjectContentType.DataPack or ProjectContentType.ResourcePack or ProjectContentType.ShaderPack =>
                extension.Equals(".zip", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".jar", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    private static string ResolveExistingPath(string path)
    {
        var info = new DirectoryInfo(path);
        return info.ResolveLinkTarget(returnFinalTarget: true)?.FullName is { } target
            ? Path.GetFullPath(target)
            : Path.GetFullPath(path);
    }

    private static bool PathEquals(string left, string right) =>
        string.Equals(Path.TrimEndingDirectorySeparator(left), Path.TrimEndingDirectorySeparator(right),
            OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

    private static void EnsureContained(string root, string candidate)
    {
        var relative = Path.GetRelativePath(root, candidate);
        if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
            Path.IsPathRooted(relative))
            throw new InvalidDataException("Resolved instance path escapes the instances directory.");
    }
}
