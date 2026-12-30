namespace BlockLauncher.Core.Instances;

public enum SyncedOption
{
    GameOptions, CommandHistory, MultiplayerServers, CreativeHotbars,
    Screenshots, ResourcePacks, DataPacks
}

public static class SyncedOptionStorage
{
    public static readonly SyncedOption[] All =
    [
        SyncedOption.GameOptions, SyncedOption.CommandHistory,
        SyncedOption.MultiplayerServers, SyncedOption.CreativeHotbars,
        SyncedOption.Screenshots, SyncedOption.ResourcePacks, SyncedOption.DataPacks
    ];

    public static bool IsAvailable(this SyncedOption value) => value != SyncedOption.DataPacks;

    public static string ToStorage(this SyncedOption value) => value switch
    {
        SyncedOption.GameOptions => "game_options",
        SyncedOption.CommandHistory => "command_history",
        SyncedOption.MultiplayerServers => "multiplayer_servers",
        SyncedOption.CreativeHotbars => "creative_hotbars",
        SyncedOption.Screenshots => "screenshots",
        SyncedOption.ResourcePacks => "resource_packs",
        SyncedOption.DataPacks => "data_packs",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };
}
