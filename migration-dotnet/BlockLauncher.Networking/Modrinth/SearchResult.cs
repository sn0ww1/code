namespace BlockLauncher.Networking.Modrinth;
public sealed record SearchResult<T>(IReadOnlyList<T> Hits,int Offset,int Limit,int TotalHits);