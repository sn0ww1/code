namespace BlockLauncher.Minecraft.Launch;
public sealed record JavaRuntimeInfo(string ExecutablePath,int MajorVersion,string Vendor,bool Is64Bit);