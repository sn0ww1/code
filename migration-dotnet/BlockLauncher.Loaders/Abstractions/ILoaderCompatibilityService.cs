using BlockLauncher.Loaders.Models;

namespace BlockLauncher.Loaders.Abstractions;

/// <summary>Checks whether a loader has published versions for a Minecraft release.</summary>
public interface ILoaderCompatibilityService
{
    Task<LoaderCompatibility> CheckAsync(
        LoaderKind loader,
        string minecraftVersion,
        CancellationToken cancellationToken = default);
}
