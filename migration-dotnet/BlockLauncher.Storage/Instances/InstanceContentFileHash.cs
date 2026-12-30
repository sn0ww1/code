using System.Security.Cryptography;

namespace BlockLauncher.Storage.Instances;

/// <summary>Calculates the SHA-1 identity used by the existing instance_files schema.</summary>
public static class InstanceContentFileHash
{
    public static async Task<string> ComputeSha1Async(string path, CancellationToken cancellationToken = default)
    {
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 64 * 1024, options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        var hash = await SHA1.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
