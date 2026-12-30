namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthProjectSearchQuery(string? Query,IReadOnlyList<string>? Facets=null,string? Index="relevance",int Offset=0,int Limit=20);