namespace BlockLauncher.Loaders.Services;
public sealed record LoaderArtifactDownloadResult(string Coordinate,string Path,long Bytes,bool AlreadyPresent);