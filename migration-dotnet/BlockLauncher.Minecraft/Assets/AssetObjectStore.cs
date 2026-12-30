using System.Security.Cryptography;
namespace BlockLauncher.Minecraft.Assets;
public sealed class AssetObjectStore(string assetsDirectory)
{
 private readonly string root=Path.GetFullPath(assetsDirectory);
 public string GetPath(string sha1){if(sha1.Length!=40||!sha1.All(Uri.IsHexDigit))throw new ArgumentException("Invalid SHA-1.",nameof(sha1));return Path.Combine(root,"objects",sha1[..2],sha1.ToLowerInvariant());}
 public async Task<bool> VerifyAsync(string sha1,long size,CancellationToken ct=default){var p=GetPath(sha1);if(!File.Exists(p)||new FileInfo(p).Length!=size)return false;await using var s=File.OpenRead(p);var actual=Convert.ToHexString(await SHA1.HashDataAsync(s,ct));return actual.Equals(sha1,StringComparison.OrdinalIgnoreCase);}
 public async Task<string> PutAsync(Stream source,string sha1,long size,CancellationToken ct=default){var dest=GetPath(sha1);Directory.CreateDirectory(Path.GetDirectoryName(dest)!);var temp=dest+"."+Guid.NewGuid().ToString("N")+".tmp";try{await using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,true)){await source.CopyToAsync(output,ct);}var info=new FileInfo(temp);if(info.Length!=size)throw new InvalidDataException("Asset size mismatch.");await using(var input=File.OpenRead(temp)){var hash=Convert.ToHexString(await SHA1.HashDataAsync(input,ct));if(!hash.Equals(sha1,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Asset SHA-1 mismatch.");}File.Move(temp,dest,true);return dest;}finally{if(File.Exists(temp))File.Delete(temp);}}
}