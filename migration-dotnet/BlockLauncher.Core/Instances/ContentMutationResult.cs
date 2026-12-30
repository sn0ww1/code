namespace BlockLauncher.Core.Instances;

public sealed record ContentMutationResult(bool Removed, InstanceFileRecord? File)
{
    public static ContentMutationResult FromFile(InstanceFileRecord file) => new(false, file);
    public static ContentMutationResult Remove() => new(true, null);
}
