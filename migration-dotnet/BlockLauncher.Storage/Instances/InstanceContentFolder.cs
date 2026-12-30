namespace BlockLauncher.Core.Instances;

public static class InstanceContentFolder
{
    public static IReadOnlyList<ProjectContentType> All { get; } =
        [ProjectContentType.Mod, ProjectContentType.DataPack,
         ProjectContentType.ResourcePack, ProjectContentType.ShaderPack];

    public static bool TryParse(string folder, out ProjectContentType type)
    {
        foreach (var candidate in All)
        {
            if (candidate.Folder().Equals(folder, StringComparison.Ordinal))
            {
                type = candidate;
                return true;
            }
        }
        type = default;
        return false;
    }
}
