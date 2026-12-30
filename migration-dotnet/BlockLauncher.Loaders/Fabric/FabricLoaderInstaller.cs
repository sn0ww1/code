using System.Net.Http.Json;
using BlockLauncher.Loaders.Abstractions;
using BlockLauncher.Loaders.Models;
using BlockLauncher.Loaders.Services;
namespace BlockLauncher.Loaders.Fabric;
public sealed class FabricLoaderInstaller : ILoaderInstaller
{
 readonly FabricMetadataProvider metadata; readonly ILoaderProfileWriter writer; readonly HttpClient http;
 public LoaderKind Kind=>LoaderKind.Fabric;
 public FabricLoaderInstaller(FabricMetadataProvider metadata,ILoaderProfileWriter writer,HttpClient http){this.metadata=metadata;this.writer=writer;this.http=http;}
 public async Task<LoaderInstallResult> InstallAsync(LoaderInstallRequest request,IProgress<LoaderInstallProgress>? progress=null,CancellationToken ct=default)
 {
  var versions=await metadata.GetVersionsAsync(request.MinecraftVersion,ct);
  var selected=LoaderVersionSelector.Select(versions,request.LoaderVersion,true);
  progress?.Report(new(LoaderInstallStage.Preparing,1,3,"Reading Fabric launcher metadata"));
  var entries=await http.GetFromJsonAsync<List<FabricMetadataEntry>>(FabricMetadataEndpoints.Loader(request.MinecraftVersion,selected.Version),ct)??throw new InvalidDataException("Fabric metadata response was empty.");
  var entry=entries.FirstOrDefault()??throw new InvalidDataException("Fabric metadata did not contain a loader profile.");
  var profile=FabricProfileBuilder.Build(request.MinecraftVersion,selected.Version,entry.LauncherMeta);
  var file=await writer.WriteAsync(request.GameDirectory,profile,ct);
  progress?.Report(new(LoaderInstallStage.Completed,3,3,"Fabric profile written"));
  var id=Path.GetFileName(Path.GetDirectoryName(file)!);
  return new(Kind,request.MinecraftVersion,selected.Version,id,Path.GetDirectoryName(file)!);
 }
 private sealed record FabricMetadataEntry(FabricLauncherMetadata LauncherMeta);
}