namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeDownloadPlan(string DestinationRoot,IReadOnlyList<JavaRuntimeFileDescriptor> Files,long TotalBytes);