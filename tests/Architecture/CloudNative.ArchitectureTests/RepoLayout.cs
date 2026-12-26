namespace CloudNative.ArchitectureTests;

/// <summary>Where the repo is; the only place a gate learns a path.</summary>
internal static class RepoLayout
{
    private static readonly string[] s_skippedDirectories = ["bin", "obj", "node_modules", ".git", ".vs", "TestResults"];

    /// <summary>The solution file, which also marks the repo root.</summary>
    public const string SolutionFile = "CloudNative.slnx";

    public static readonly string Root = FindRoot();

    public static string Abs(string relative) =>
        Path.GetFullPath(Path.Combine(FindRootOrBase(), relative.Replace('/', Path.DirectorySeparatorChar)));

    public static string Rel(string absolute) => Path.GetRelativePath(Root, absolute).Replace('\\', '/');

    /// <summary>File text with LF endings, so a gate behaves the same on every checkout.</summary>
    public static string Read(string relative) => File.ReadAllText(Abs(relative)).Replace("\r\n", "\n");

    public static bool Exists(string relative) => File.Exists(Abs(relative)) || Directory.Exists(Abs(relative));

    /// <summary>Files under the repo (or a subfolder) matching a pattern, skipping build output and dependencies.</summary>
    public static IEnumerable<string> Files(string pattern, string? under = null)
    {
        string start = under is null ? Root : Abs(under);
        if (!Directory.Exists(start))
        {
            return [];
        }

        return Directory.EnumerateFiles(start, pattern, SearchOption.AllDirectories)
            .Where(f => !Rel(f).Split('/').Any(part => s_skippedDirectories.Contains(part, StringComparer.OrdinalIgnoreCase)))
            .OrderBy(f => Rel(f), StringComparer.Ordinal);
    }

    private static string FindRootOrBase() => Root ?? FindRoot();

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, SolutionFile)))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"{SolutionFile} not found above {AppContext.BaseDirectory}");
    }
}
