namespace BlockLauncher.Minecraft.Metadata;
public sealed record ResolvedLibrary(string Coordinate,string FilePath,Uri DownloadUri,string Sha1,long Size,bool IsNative);