using System.Text.Json;
namespace BlockLauncher.Minecraft.Assets;
public sealed class AssetIndexReader(JsonSerializerOptions? options=null)
{
 private readonly JsonSerializerOptions json=options??new(JsonSerializerDefaults.Web);
 public async Task<AssetIndexDocument> ReadAsync(string path,string id,CancellationToken ct=default){await using var stream=File.OpenRead(path);var doc=await JsonSerializer.DeserializeAsync<AssetIndexDocument>(stream,json,ct)??throw new InvalidDataException("Asset index is empty.");if(doc.Id!=id)throw new InvalidDataException("Asset index id mismatch.");AssetIndexValidator.Validate(doc);return doc;}
}