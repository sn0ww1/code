namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeFileDescriptor(string Path,string Type,string Url,long Size,string? Sha1,bool Executable);