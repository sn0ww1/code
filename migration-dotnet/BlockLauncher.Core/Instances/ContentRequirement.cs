namespace BlockLauncher.Core.Instances;

public enum ContentRequirement
{
    Required,
    Optional,
    Unsupported,
    Unknown
}

public static class ContentRequirementStorage
{
    public static string ToStorage(this ContentRequirement value) => value switch
    {
        ContentRequirement.Required => "required",
        ContentRequirement.Optional => "optional",
        ContentRequirement.Unsupported => "unsupported",
        ContentRequirement.Unknown => "unknown",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentRequirement ParseContentRequirement(string value) => value switch
    {
        "required" => ContentRequirement.Required,
        "optional" => ContentRequirement.Optional,
        "unsupported" => ContentRequirement.Unsupported,
        "unknown" => ContentRequirement.Unknown,
        _ => throw new FormatException($"Unknown content requirement: {value}")
    };
}
