namespace BlockLauncher.Core.Instances;

public enum ContentRequirement
{
    Required,
    Optional,
    Unsupported,
    Unknown
}

public static class ContentRequirementStorageValues
{
    public static string ToStorage(this ContentRequirement value) => value switch
    {
        ContentRequirement.Required => "required",
        ContentRequirement.Optional => "optional",
        ContentRequirement.Unsupported => "unsupported",
        ContentRequirement.Unknown => "unknown",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentRequirement Parse(string value) => value switch
    {
        "required" => ContentRequirement.Required,
        "optional" => ContentRequirement.Optional,
        "unsupported" => ContentRequirement.Unsupported,
        "unknown" => ContentRequirement.Unknown,
        _ => throw new InvalidDataException($"Unknown content requirement '{value}'.")
    };
}

/// <summary>Content/project entry associated with an instance content set.</summary>
public sealed record ContentEntryRecord(
    string Id,
    string InstanceId,
    string ContentSetId,
    string? FileId,
    string ProjectType,
    string? ProjectId,
    string? VersionId,
    ContentSourceKind SourceKind,
    ContentRequirement ServerRequirement,
    ContentRequirement ClientRequirement,
    bool Enabled,
    long AddedAt,
    long ModifiedAt);
