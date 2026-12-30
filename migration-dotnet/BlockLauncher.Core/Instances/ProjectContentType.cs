namespace BlockLauncher.Core.Instances;

/// <summary>Minecraft folders scanned for launcher-managed content files.</summary>
public enum ProjectContentType { Mod, DataPack, ResourcePack, ShaderPack }

public static class ProjectContentTypeValues
{
    public static string Folder(this ProjectContentType value) => value switch
    {
        ProjectContentType.Mod => "mods",
        ProjectContentType.DataPack => "datapacks",
        ProjectContentType.ResourcePack => "resourcepacks",
        ProjectContentType.ShaderPack => "shaderpacks",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    public static ProjectContentType? FromRelativePath(string path)
    {
        var normalized = path.Replace('\\', '/');
        var folder = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return folder switch
        {
            "mods" => ProjectContentType.Mod,
            "datapacks" => ProjectContentType.DataPack,
            "resourcepacks" => ProjectContentType.ResourcePack,
            "shaderpacks" => ProjectContentType.ShaderPack,
            _ => null
        };
    }
}
