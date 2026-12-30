namespace BlockLauncher.Core.Instances;

public sealed record InstanceMemoryOverride(int? MinimumMegabytes, int? MaximumMegabytes)
{
    public InstanceMemoryOverride Validate()
    {
        if (MinimumMegabytes is <= 0 || MaximumMegabytes is <= 0)
            throw new ArgumentOutOfRangeException(nameof(MinimumMegabytes), "Memory values must be positive.");
        if (MinimumMegabytes.HasValue && MaximumMegabytes.HasValue && MinimumMegabytes > MaximumMegabytes)
            throw new ArgumentException("Minimum memory cannot exceed maximum memory.");
        return this;
    }
}
