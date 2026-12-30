namespace BlockLauncher.Core.Instances;

/// <summary>Nullable fields represent values to update; use OptionalValue to distinguish null from unchanged.</summary>
public sealed record EditInstancePatch(
    string? Name = null,
    string? InstallStage = null,
    string? LauncherFeatureVersion = null,
    string? UpdateChannel = null,
    OptionalValue<string?> IconPath = default,
    OptionalValue<long?> LastPlayed = default,
    long? SubmittedTimePlayed = null,
    long? RecentTimePlayed = null,
    IReadOnlyList<string>? GroupIds = null,
    InstanceLinkRecord? Link = null,
    string? LaunchOverridesJson = null,
    ContentSetPatch? ContentSet = null);

public readonly record struct OptionalValue<T>(bool IsSet, T Value)
{
    public static OptionalValue<T> Unchanged => default;
    public static OptionalValue<T> Set(T value) => new(true, value);
}
