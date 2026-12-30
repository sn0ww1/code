namespace BlockLauncher.Minecraft.Runtime;
public static class JavaRuntimeCompatibility { public static bool SupportsMinecraft(Version java,Version required)=>java.Major>=required.Major; }