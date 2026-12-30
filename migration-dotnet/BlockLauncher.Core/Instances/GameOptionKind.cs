namespace BlockLauncher.Core.Instances;

public enum GameOptionKind { Vanilla, External }

public sealed record StoredOption(
    string OptionId, GameOptionKind Kind, string? RawKey,
    CanonicalValue? Value, bool Seeded, ulong Revision);

public sealed record StoredPreference(bool Enabled, ulong Revision);
