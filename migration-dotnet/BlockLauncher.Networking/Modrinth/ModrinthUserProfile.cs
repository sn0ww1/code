namespace BlockLauncher.Networking.Modrinth;
public sealed record ModrinthUserProfile(string Id,string Username,string? Name,string? Email,string? AvatarUrl,string Role,DateTimeOffset? Created);