namespace BlockLauncher.Minecraft.Runtime;
public sealed record JavaRuntimeInstallResult(string Component,string Version,string ExecutablePath,int FilesInstalled,long BytesInstalled);