namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeSelection(string ExecutablePath,Version Version,bool IsBundled,bool IsCompatible,string Source);