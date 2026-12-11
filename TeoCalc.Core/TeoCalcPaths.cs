namespace TeoCalc.Core;

/// <summary>
/// Resolves shipped <c>Resource/</c> next to the app (publish) or under the checkout (dev).
/// </summary>
public static class TeoCalcPaths
{
  private static readonly Lazy<string> ResourceRootLazy = new(ResolveResourceRoot);

  /// <summary>Runtime asset root: <c>{app}/Resource</c> or checkout <c>Resource/</c>.</summary>
  public static string ResourceRoot => ResourceRootLazy.Value;

  /// <summary>Checkout root when <c>TeoCalc.slnx</c> is found; otherwise <see langword="null"/>.</summary>
  public static string? TryFindRepositoryRoot()
  {
    DirectoryInfo? dir = new(AppContext.BaseDirectory);
    while (dir is not null)
    {
      if (File.Exists(Path.Combine(dir.FullName, "TeoCalc.slnx")))
        return dir.FullName;
      dir = dir.Parent;
    }

    return null;
  }

  public static string FindRepositoryRoot() =>
    TryFindRepositoryRoot()
    ?? throw new DirectoryNotFoundException(
      "TeoCalc repository root not found (TeoCalc.slnx). For published hosts, Resource/ must sit next to the exe.");

  public static string ResourcePath(string relativePath) =>
    Path.Combine(ResourceRoot, relativePath);

  private static string ResolveResourceRoot()
  {
    string bundled = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "Resource"));
    if (IsValidResourceRoot(bundled))
      return bundled;

    string? repo = TryFindRepositoryRoot();
    if (repo is not null)
    {
      string source = Path.Combine(repo, "Resource");
      if (IsValidResourceRoot(source))
        return source;
    }

    throw new DirectoryNotFoundException(
      $"TeoCalc Resource/ not found. Expected '{bundled}' (publish) or checkout Resource/ next to TeoCalc.slnx.");
  }

  private static bool IsValidResourceRoot(string path) =>
    Directory.Exists(path)
    && (File.Exists(Path.Combine(path, "Config", "TeoCalcCatalog.json"))
        || Directory.Exists(Path.Combine(path, "Config")));
}
