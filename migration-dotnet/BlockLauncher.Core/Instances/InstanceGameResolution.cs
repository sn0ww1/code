namespace BlockLauncher.Core.Instances;

public sealed record InstanceGameResolution(int Width, int Height)
{
    public InstanceGameResolution Validate()
    {
        if (Width <= 0 || Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(Width), "Resolution dimensions must be positive.");
        return this;
    }
}
