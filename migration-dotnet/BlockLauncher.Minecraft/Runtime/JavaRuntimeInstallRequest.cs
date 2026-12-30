namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeInstallRequest(string Component,string Version,string RuntimeDirectory,bool ReplaceExisting=false);