namespace BlockLauncher.Loaders.Fabric;
public sealed record FabricLauncherMetadata(FabricLauncherLibraries Libraries, FabricMainClass MainClass);
public sealed record FabricLauncherLibraries(IReadOnlyList<FabricLibraryEntry> Client, IReadOnlyList<FabricLibraryEntry> Common, IReadOnlyList<FabricLibraryEntry> Development);
public sealed record FabricLibraryEntry(string Name, string Url);
public sealed record FabricMainClass(string Client, string Server);