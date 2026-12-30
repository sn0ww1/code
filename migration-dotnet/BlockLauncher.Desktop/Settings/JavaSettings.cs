namespace BlockLauncher.Desktop.Settings;
public sealed record JavaSettings(string? JavaPath,bool AutoDetect,bool PreferBundledRuntime,int? MaximumMemoryMb);