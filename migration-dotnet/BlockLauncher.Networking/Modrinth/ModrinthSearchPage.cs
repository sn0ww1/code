namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthSearchPage(IReadOnlyList<ProjectSearchHit> Hits,int Offset,int Limit,int TotalHits);