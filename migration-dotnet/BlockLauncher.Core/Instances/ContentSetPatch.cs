namespace BlockLauncher.Core.Instances;

public sealed record ContentSetPatch(
    string? GameVersion = null,
    uint? ProtocolVersion = null,
    bool ClearProtocolVersion = false,
    MinecraftLoader? Loader = null,
    OptionalValue<string?> LoaderVersion = default,
    ContentSourceKind? SourceKind = null);
