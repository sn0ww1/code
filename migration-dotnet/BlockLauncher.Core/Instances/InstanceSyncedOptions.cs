namespace BlockLauncher.Core.Instances;

/// <summary>Sync toggles exposed by the upstream instance model.</summary>
public sealed record InstanceSyncedOptions(
    bool GameOptions = false,
    bool CommandHistory = false,
    bool MultiplayerServers = false,
    bool CreativeHotbars = false,
    bool Screenshots = false,
    bool ResourcePacks = false,
    bool DataPacks = false);

public enum InstanceSyncedOption
{
    GameOptions,
    CommandHistory,
    MultiplayerServers,
    CreativeHotbars,
    Screenshots,
    ResourcePacks,
    DataPacks
}

public static class InstanceSyncedOptionValues
{
    public static string ToStorage(this InstanceSyncedOption value) => value switch
    {
        InstanceSyncedOption.GameOptions => "game_options",
        InstanceSyncedOption.CommandHistory => "command_history",
        InstanceSyncedOption.MultiplayerServers => "multiplayer_servers",
        InstanceSyncedOption.CreativeHotbars => "creative_hotbars",
        InstanceSyncedOption.Screenshots => "screenshots",
        InstanceSyncedOption.ResourcePacks => "resource_packs",
        InstanceSyncedOption.DataPacks => "data_packs",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static bool IsAvailable(this InstanceSyncedOption value) =>
        value != InstanceSyncedOption.DataPacks;
}
