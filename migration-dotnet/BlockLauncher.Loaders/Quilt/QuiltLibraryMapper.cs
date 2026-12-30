using BlockLauncher.Loaders.Models;
namespace BlockLauncher.Loaders.Quilt;
public static class QuiltLibraryMapper { public static IReadOnlyList<LoaderLibrary> Map(IEnumerable<QuiltLibrary> libraries)=>libraries.Select(x=>new LoaderLibrary(x.Name,x.Url)).ToArray(); }