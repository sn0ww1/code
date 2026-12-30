namespace BlockLauncher.Core.Instances;

public enum InstanceLinkKind
{
    Unmanaged,
    ModrinthModpack,
    ServerProject,
    ServerProjectModpack,
    ModrinthHosting,
    ImportedModpack,
    SharedInstance
}

public static class InstanceLinkKindStorage
{
    public static string ToStorage(this InstanceLinkKind kind) => kind switch
    {
        InstanceLinkKind.Unmanaged => "unmanaged",
        InstanceLinkKind.ModrinthModpack => "modrinth_modpack",
        InstanceLinkKind.ServerProject => "server_project",
        InstanceLinkKind.ServerProjectModpack => "server_project_modpack",
        InstanceLinkKind.ModrinthHosting => "modrinth_hosting",
        InstanceLinkKind.ImportedModpack => "imported_modpack",
        InstanceLinkKind.SharedInstance => "shared_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
