using BlockLauncher.Loaders.Services;
namespace BlockLauncher.Loaders.Fabric;
public static class FabricLibraryMapper
{
 public static IReadOnlyList<FabricLibrary> Map(IEnumerable<FabricLibraryEntry> entries)
 {
  return entries.Select(entry=> { var coordinate=MavenCoordinate.Parse(entry.Name); var url=entry.Url.TrimEnd('/')+"/"+coordinate.RelativePath; return new FabricLibrary(entry.Name,url); }).DistinctBy(x=>x.Name,StringComparer.Ordinal).ToArray();
 }
}