namespace BlockLauncher.Backend.Models;
public sealed record ApiResponse<T>(T Data,string? RequestId=null);