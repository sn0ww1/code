namespace BlockLauncher.Loaders.Forge;
public sealed record ForgeProcessorData(string Jar,IReadOnlyList<string> Classpath,string? MainClass,IReadOnlyList<string> Arguments);