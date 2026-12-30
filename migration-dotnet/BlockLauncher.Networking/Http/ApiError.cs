using System.Text.Json.Serialization;
namespace BlockLauncher.Networking.Http;
public sealed record ApiError([property: JsonPropertyName("error")] string? Error,[property: JsonPropertyName("description")] string? Description,[property: JsonPropertyName("status")] int? Status);