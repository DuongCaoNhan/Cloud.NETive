namespace CloudNative.ArchitectureTests;

/// <summary>Every project is reachable from the solution; a project outside it is silently skipped by dotnet test.</summary>
public class SolutionGates
{
    /// <summary>Project paths allowed outside the solution, each with the reason.</summary>
    private static readonly Dictionary<string, string> s_knownUnregisteredProjects = new(StringComparer.OrdinalIgnoreCase)
    {
        // ["src/Legacy/Legacy.csproj"] = "Kept for reference until K12 removes it.",
    };

    [Fact]
    public void SolutionFile_ShouldExist()
    {
        Assert.True(RepoLayout.Exists(RepoLayout.SolutionFile),
            $"{RepoLayout.SolutionFile} does not exist. Create it: dotnet new sln --format slnx");
    }

    [Fact]
    public void AllProjects_ShouldBe_InSolutionFile()
    {
        string solution = RepoLayout.Read(RepoLayout.SolutionFile).Replace('\\', '/');
        var unregistered = RepoLayout.Files("*.csproj")
            .Select(RepoLayout.Rel)
            .Where(p => !solution.Contains(p, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var offenders = unregistered.Where(p => !s_knownUnregisteredProjects.ContainsKey(p)).ToList();
        var stale = s_knownUnregisteredProjects.Keys.Where(p => !unregistered.Contains(p)).ToList();
        Assert.True(offenders.Count == 0,
            $"Projects missing from {RepoLayout.SolutionFile} (a test project outside it is silently skipped):\n" + string.Join("\n", offenders));
        Assert.True(stale.Count == 0, "KnownUnregisteredProjects entries that no longer apply; remove them:\n" + string.Join("\n", stale));
    }
}
