namespace BlockLauncher.Core.Instances;

public static class InstanceContentSourceMapper
{
    public static ContentSourceKind FromLink(InstanceLinkKind kind) => kind switch
    {
        InstanceLinkKind.Unmanaged => ContentSourceKind.Local,
        InstanceLinkKind.ModrinthModpack => ContentSourceKind.ModrinthModpack,
        InstanceLinkKind.ServerProject or InstanceLinkKind.ServerProjectModpack => ContentSourceKind.ServerProject,
        InstanceLinkKind.ModrinthHosting => ContentSourceKind.ModrinthHosting,
        InstanceLinkKind.ImportedModpack => ContentSourceKind.ImportedModpack,
        InstanceLinkKind.SharedInstance => ContentSourceKind.SharedInstance,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
