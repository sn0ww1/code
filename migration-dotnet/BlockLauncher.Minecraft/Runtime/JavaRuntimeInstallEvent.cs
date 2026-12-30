namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeInstallEvent(JavaRuntimeInstallState State,string Message,int CompletedFiles,int TotalFiles);