using System.Net.Http;
namespace BlockLauncher.Minecraft.Assets;
public sealed class AssetDownloadService(HttpClient http,AssetObjectStore store)
{
 public async Task<AssetDownloadResult> DownloadAsync(AssetObjectDownload item,CancellationToken ct=default){if(await store.VerifyAsync(item.Hash,item.Size,ct))return new(item.LogicalName,store.GetPath(item.Hash),item.Size,item.Hash,true);using var response=await http.GetAsync(item.Url,HttpCompletionOption.ResponseHeadersRead,ct);response.EnsureSuccessStatusCode();await using var stream=await response.Content.ReadAsStreamAsync(ct);var path=await store.PutAsync(stream,item.Hash,item.Size,ct);return new(item.LogicalName,path,item.Size,item.Hash,false);}
}