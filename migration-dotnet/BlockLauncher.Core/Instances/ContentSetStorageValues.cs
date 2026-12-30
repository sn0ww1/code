namespace BlockLauncher.Core.Instances;

public static class ContentSetStorageValues
{
    public static string ToStorage(this ContentSourceKind value) => value switch
    {
        ContentSourceKind.Local => "local",
        ContentSourceKind.ModrinthModpack => "modrinth_modpack",
        ContentSourceKind.ServerProject => "server_project",
        ContentSourceKind.ModrinthHosting => "modrinth_hosting",
        ContentSourceKind.ImportedModpack => "imported_modpack",
        ContentSourceKind.SharedInstance => "shared_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static string ToStorage(this ContentSetStatus value) => value switch
    {
        ContentSetStatus.Available => "available",
        ContentSetStatus.Installing => "installing",
        ContentSetStatus.Stale => "stale",
        ContentSetStatus.MissingFiles => "missing_files",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSourceKind ParseSourceKind(string value) => value switch
    {
        "local" => ContentSourceKind.Local,
        "modrinth_modpack" => ContentSourceKind.ModrinthModpack,
        "server_project" => ContentSourceKind.ServerProject,
        "modrinth_hosting" => ContentSourceKind.ModrinthHosting,
        "imported_modpack" => ContentSourceKind.ImportedModpack,
        "shared_instance" => ContentSourceKind.SharedInstance,
        _ => throw new InvalidDataException($"Unknown content source kind '{value}'.")
    };

    public static ContentSetStatus ParseStatus(string value) => value switch
    {
        "available" => ContentSetStatus.Available,
        "installing" => ContentSetStatus.Installing,
        "stale" => ContentSetStatus.Stale,
        "missing_files" => ContentSetStatus.MissingFiles,
        _ => throw new InvalidDataException($"Unknown content-set status '{value}'.")
    };
}
