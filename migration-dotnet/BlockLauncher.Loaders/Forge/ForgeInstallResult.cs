namespace BlockLauncher.Loaders.Forge;
public sealed record ForgeInstallResult(string ProfileId,string ProfilePath,int LibrariesInstalled,IReadOnlyList<string> Warnings);