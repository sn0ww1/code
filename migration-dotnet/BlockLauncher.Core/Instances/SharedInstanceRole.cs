namespace BlockLauncher.Core.Instances;

public enum SharedInstanceRole { Owner, Member }

public static class SharedInstanceRoleStorage
{
    public static bool IsMember(this SharedInstanceRole value) => value == SharedInstanceRole.Member;

    public static string ToStorage(this SharedInstanceRole value) => value switch
    {
        SharedInstanceRole.Owner => "owner",
        SharedInstanceRole.Member => "member",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static SharedInstanceRole ParseSharedInstanceRole(string value) => value switch
    {
        "owner" => SharedInstanceRole.Owner,
        "member" => SharedInstanceRole.Member,
        _ => throw new FormatException($"Unknown shared instance role: {value}")
    };
}
