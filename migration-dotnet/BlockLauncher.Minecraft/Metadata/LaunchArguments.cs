namespace BlockLauncher.Minecraft.Metadata;
public sealed record LaunchArguments(IReadOnlyList<string> Game,IReadOnlyList<string> Jvm);