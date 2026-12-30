using BlockLauncher.Core.Instances;

namespace BlockLauncher.Storage.Instances;

public sealed record InstanceContentReconciliationResult(
    IReadOnlyList<InstanceFileRecord> Files,
    int Added,
    int Updated,
    int MarkedMissing);
