namespace BlockLauncher.Core.Instances;

public enum ContentSetRemoteRefType { SharedContentSet, HostingInstance }

public static class ContentSetRemoteRefStorageValues
{
    public static string ToStorage(this ContentSetRemoteRefType value) => value switch
    {
        ContentSetRemoteRefType.SharedContentSet => "shared_content_set",
        ContentSetRemoteRefType.HostingInstance => "hosting_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSetRemoteRefType Parse(string value) => value switch
    {
        "shared_content_set" => ContentSetRemoteRefType.SharedContentSet,
        "hosting_instance" => ContentSetRemoteRefType.HostingInstance,
        _ => throw new InvalidDataException($"Unknown remote reference type '{value}'.")
    };
}

public sealed record ContentSetRemoteRefRecord(string ContentSetId, ContentSetRemoteRefType RefType, string RefId);
