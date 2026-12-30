namespace BlockLauncher.Networking.Http;
public sealed record ApiPage<T>(IReadOnlyList<T> Items,Pagination Pagination);