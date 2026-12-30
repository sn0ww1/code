namespace BlockLauncher.Core.Instances;

public enum ContentSetStatus { Available, Installing, Stale, MissingFiles }

public static class ContentSetStatusStorage
{
    public static string ToStorage(this ContentSetStatus value) => value switch
    {
        ContentSetStatus.Available => "available",
        ContentSetStatus.Installing => "installing",
        ContentSetStatus.Stale => "stale",
        ContentSetStatus.MissingFiles => "missing_files",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSetStatus ParseContentSetStatus(string value) => value switch
    {
        "available" => ContentSetStatus.Available,
        "installing" => ContentSetStatus.Installing,
        "stale" => ContentSetStatus.Stale,
        "missing_files" => ContentSetStatus.MissingFiles,
        _ => throw new FormatException($"Unknown content set status: {value}")
    };
}
