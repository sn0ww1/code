namespace BlockLauncher.Minecraft.Runtime;
public sealed class JavaRuntimeInstallException(string message,Exception? inner=null):Exception(message,inner);