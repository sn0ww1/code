using BlockLauncher.Loaders.Models;
namespace BlockLauncher.Loaders.Fabric;
public static class FabricProfileBuilder
{
 public static LoaderProfile Build(string minecraftVersion,string loaderVersion,FabricLauncherMetadata metadata)
 {
  ArgumentNullException.ThrowIfNull(metadata);
  var libs=FabricLibraryMapper.Map(metadata.Libraries.Common.Concat(metadata.Libraries.Client));
  return new LoaderProfile(LoaderKind.Fabric,loaderVersion,minecraftVersion,metadata.MainClass.Client,Array.Empty<string>(),Array.Empty<string>(),libs.Select(x=>new LoaderLibrary(x.Name,x.Url)).ToArray());
 }
}