namespace BlockLauncher.Networking.Http;
public sealed record ApiErrorDetail(string Code,string Message,string? Field = null);