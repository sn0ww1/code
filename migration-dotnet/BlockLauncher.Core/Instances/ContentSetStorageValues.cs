namespace BlockLauncher.Core.Instances;

public static class ContentSetStorageValues
{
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
