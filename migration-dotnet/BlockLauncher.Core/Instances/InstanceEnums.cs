namespace BlockLauncher.Core.Instances;

public enum InstanceInstallStage
{
    Installed,
    MinecraftInstalling,
    PackInstalled,
    PackInstalling,
    NotInstalled
}

public enum LauncherFeatureVersion
{
    None,
    MigratedServerLastPlayTime,
    MigratedLaunchHooks
}

public enum MinecraftLoader
{
    Vanilla,
    Forge,
    Fabric,
    Quilt,
    NeoForge
}

public static class InstanceStorageValues
{
    public static string ToStorage(this InstanceInstallStage value) => value switch
    {
        InstanceInstallStage.Installed => "installed",
        InstanceInstallStage.MinecraftInstalling => "minecraft_installing",
        InstanceInstallStage.PackInstalled => "pack_installed",
        InstanceInstallStage.PackInstalling => "pack_installing",
        InstanceInstallStage.NotInstalled => "not_installed",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static string ToStorage(this LauncherFeatureVersion value) => value switch
    {
        LauncherFeatureVersion.None => "none",
        LauncherFeatureVersion.MigratedServerLastPlayTime => "migrated_server_last_play_time",
        LauncherFeatureVersion.MigratedLaunchHooks => "migrated_launch_hooks",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static string ToStorage(this MinecraftLoader value) => value switch
    {
        MinecraftLoader.Vanilla => "vanilla",
        MinecraftLoader.Forge => "forge",
        MinecraftLoader.Fabric => "fabric",
        MinecraftLoader.Quilt => "quilt",
        MinecraftLoader.NeoForge => "neoforge",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };
}
