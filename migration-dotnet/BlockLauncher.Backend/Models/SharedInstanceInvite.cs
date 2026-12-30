namespace BlockLauncher.Backend.Models;
public sealed record SharedInstanceInvite(string Id,string InstanceId,string InviterId,string Role,DateTimeOffset ExpiresAt);