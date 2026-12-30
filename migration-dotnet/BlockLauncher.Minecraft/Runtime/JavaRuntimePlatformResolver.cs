using System.Runtime.InteropServices;
namespace BlockLauncher.Minecraft.Runtime;
public static class JavaRuntimePlatformResolver
{
 public static JavaRuntimePlatform Current => OperatingSystem.IsWindows()
  ? RuntimeInformation.ProcessArchitecture==Architecture.Arm64?JavaRuntimePlatform.WindowsArm64:JavaRuntimePlatform.WindowsX64
  : OperatingSystem.IsMacOS()
   ? RuntimeInformation.ProcessArchitecture==Architecture.Arm64?JavaRuntimePlatform.MacOsArm64:JavaRuntimePlatform.MacOsX64
   : RuntimeInformation.ProcessArchitecture==Architecture.Arm64?JavaRuntimePlatform.LinuxArm64:JavaRuntimePlatform.LinuxX64;
}