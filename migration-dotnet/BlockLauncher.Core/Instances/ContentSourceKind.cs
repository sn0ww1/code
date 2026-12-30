namespace BlockLauncher.Core.Instances;

public enum ContentSourceKind
{
    Local,
    ModrinthModpack,
    ServerProject,
    ModrinthHosting,
    ImportedModpack,
    SharedInstance
}

public static class ContentSourceKindStorage
{
    public static bool IsSharedInstanceManaged(this ContentSourceKind value) =>
        value is ContentSourceKind.SharedInstance or ContentSourceKind.ModrinthModpack or ContentSourceKind.ImportedModpack;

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

    public static ContentSourceKind ParseContentSourceKind(string value) => value switch
    {
        "local" => ContentSourceKind.Local,
        "modrinth_modpack" => ContentSourceKind.ModrinthModpack,
        "server_project" => ContentSourceKind.ServerProject,
        "modrinth_hosting" => ContentSourceKind.ModrinthHosting,
        "imported_modpack" => ContentSourceKind.ImportedModpack,
        "shared_instance" => ContentSourceKind.SharedInstance,
        _ => throw new FormatException($"Unknown content source kind: {value}")
    };
}
