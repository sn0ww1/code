using System.Text.Json;
namespace BlockLauncher.Minecraft.Assets;
public sealed class AssetIndexManifestStore(string directory)
{
 private readonly string root=Path.GetFullPath(directory);private readonly JsonSerializerOptions json=new(JsonSerializerDefaults.Web){WriteIndented=true};
 public async Task SaveAsync(AssetIndexManifest manifest,CancellationToken ct=default){Directory.CreateDirectory(root);var path=Path.Combine(root,manifest.Id+".json");var temp=path+".tmp";await using(var s=File.Create(temp))await JsonSerializer.SerializeAsync(s,manifest,json,ct);File.Move(temp,path,true);}
 public async Task<AssetIndexManifest?> ReadAsync(string id,CancellationToken ct=default){var path=Path.Combine(root,id+".json");if(!File.Exists(path))return null;await using var s=File.OpenRead(path);return await JsonSerializer.DeserializeAsync<AssetIndexManifest>(s,json,ct);}
}