namespace BlockLauncher.Loaders.Models;
public sealed record LoaderLibrary(string Name,string Url,string? Sha1=null,long? Size=null);