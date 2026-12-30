namespace BlockLauncher.Core.Instances;

public sealed record InstancePlaytimeDelta(string InstanceId, ulong Seconds)
{
    public long ToStorageValue()
    {
        if (Seconds > long.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(Seconds), "Playtime exceeds SQLite INTEGER range.");
        return (long)Seconds;
    }
}
