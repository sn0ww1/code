using System.Text.Json;
namespace BlockLauncher.Minecraft.Assets;
public sealed class AssetIndexWriter(JsonSerializerOptions? options=null)
{
 private readonly JsonSerializerOptions json=options??new(JsonSerializerDefaults.Web){WriteIndented=true};
 public async Task WriteAsync(string path,AssetIndexDocument index,CancellationToken ct=default){AssetIndexValidator.Validate(index);Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{await using(var stream=File.Create(temp))await JsonSerializer.SerializeAsync(stream,index,json,ct);File.Move(temp,path,true);}finally{if(File.Exists(temp))File.Delete(temp);}}
}