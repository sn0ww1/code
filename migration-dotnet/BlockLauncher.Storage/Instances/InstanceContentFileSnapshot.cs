using BlockLauncher.Core.Instances;

namespace BlockLauncher.Storage.Instances;

/// <summary>A persisted file paired with its current filesystem presence.</summary>
public sealed record InstanceContentFileSnapshot(InstanceFileRecord Record, bool Present);
