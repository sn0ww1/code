using System.Security.Cryptography;
using BlockLauncher.Loaders.Models;
namespace BlockLauncher.Loaders.Services;
public sealed class LoaderArtifactDownloader(HttpClient http)
{
 public async Task<string> DownloadAsync(LoaderArtifact artifact,string root,CancellationToken ct=default)
 {
  ArgumentNullException.ThrowIfNull(artifact);
  var relative=artifact.RelativePath.Replace('\\','/');
  if(Path.IsPathRooted(relative)||relative.Split('/').Any(x=>x==".."||x==".")) throw new InvalidDataException("Unsafe artifact path.");
  var basePath=Path.GetFullPath(root); var destination=Path.GetFullPath(Path.Combine(basePath,relative));
  if(!destination.StartsWith(basePath+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Artifact path escapes library directory.");
  Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
  var temp=destination+"."+Guid.NewGuid().ToString("N")+".part";
  try {
   using var response=await http.GetAsync(artifact.Url,HttpCompletionOption.ResponseHeadersRead,ct); response.EnsureSuccessStatusCode();
   await using(var input=await response.Content.ReadAsStreamAsync(ct))
   await using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None,81920,true)) await input.CopyToAsync(output,ct);
   var info=new FileInfo(temp); if(artifact.Size is long expected&&info.Length!=expected) throw new InvalidDataException("Downloaded artifact size mismatch.");
   if(!string.IsNullOrWhiteSpace(artifact.Sha1)) { await using var stream=File.OpenRead(temp); var hash=Convert.ToHexString(await SHA1.HashDataAsync(stream,ct)).ToLowerInvariant(); if(!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(hash),System.Text.Encoding.ASCII.GetBytes(artifact.Sha1.ToLowerInvariant()))) throw new InvalidDataException("Downloaded artifact SHA-1 mismatch."); }
   File.Move(temp,destination,true); return destination;
  } finally { if(File.Exists(temp)) File.Delete(temp); }
 }
}