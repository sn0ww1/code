namespace BlockLauncher.Core.Instances;

public static class ContentSetRemoteRefStorageValues
{
    public static ContentSetRemoteRefType Parse(string value) => value switch
    {
        "shared_content_set" => ContentSetRemoteRefType.SharedContentSet,
        "hosting_instance" => ContentSetRemoteRefType.HostingInstance,
        _ => throw new InvalidDataException($"Unknown remote reference type '{value}'.")
    };
}

public sealed record ContentSetRemoteRefRecord(string ContentSetId, ContentSetRemoteRefType RefType, string RefId);
