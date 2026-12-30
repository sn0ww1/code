namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeInstallProgress(int CompletedFiles,int TotalFiles,long CompletedBytes,long TotalBytes,string? CurrentFile);