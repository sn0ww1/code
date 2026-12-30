namespace BlockLauncher.Loaders.NeoForge;
public sealed record NeoForgeInstallerProgress(NeoForgeInstallerStage Stage,int Completed,int Total,string? Detail);