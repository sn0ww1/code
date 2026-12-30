using System.Text.Json;
using BlockLauncher.Loaders.Abstractions;
using BlockLauncher.Loaders.Models;
namespace BlockLauncher.Loaders.Services;
public sealed class LoaderProfileWriter : ILoaderProfileWriter
{
 readonly JsonSerializerOptions json=new(JsonSerializerDefaults.Web){WriteIndented=true};
 public async Task<string> WriteAsync(string gameDirectory,LoaderProfile profile,CancellationToken ct=default)
 {
  var id=profile.Version+"-"+profile.Loader.ToString().ToLowerInvariant();
  var root=Path.Combine(Path.GetFullPath(gameDirectory),"versions",id); Directory.CreateDirectory(root);
  var file=Path.Combine(root,id+".json");
  var data=new {id, inheritsFrom=profile.MinecraftVersion, mainClass=profile.MainClass,
   libraries=(profile.Libraries??Array.Empty<LoaderLibrary>()).Select(x=>new {name=x.Name,url=x.Url,downloads=new {artifact=new {url=x.Url,sha1=x.Sha1,size=x.Size}}}).ToArray(),
   arguments=new {game=profile.GameArguments,jvm=profile.JvmArguments}};
  var temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
  try { await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(data,json),ct); File.Move(temp,file,true); return file; }
  finally { if(File.Exists(temp)) File.Delete(temp); }
 }
}