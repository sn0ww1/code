namespace BlockLauncher.Loaders.Forge;
public sealed record ForgeInstallerProgress(ForgeInstallerStage Stage,int Completed,int Total,string? Detail);