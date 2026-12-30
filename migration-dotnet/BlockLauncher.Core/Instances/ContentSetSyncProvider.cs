namespace BlockLauncher.Core.Instances;

public enum ContentSetSyncProvider { SharedInstance }

public static class ContentSetSyncProviderStorage
{
    public static string ToStorage(this ContentSetSyncProvider value) => value switch
    {
        ContentSetSyncProvider.SharedInstance => "shared_instance",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ContentSetSyncProvider ParseContentSetSyncProvider(string value) => value switch
    {
        "shared_instance" => ContentSetSyncProvider.SharedInstance,
        _ => throw new FormatException($"Unknown content set sync provider: {value}")
    };
}
