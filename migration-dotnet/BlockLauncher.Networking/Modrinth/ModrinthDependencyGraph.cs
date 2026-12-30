namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthDependencyGraph(string RootProjectId,IReadOnlyDictionary<string,IReadOnlyList<string>> Edges);