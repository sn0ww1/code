namespace BlockLauncher.Backend.Models;
public sealed record ApiPageResult<T>(IReadOnlyList<T> Items,int Offset,int Limit,int Total);