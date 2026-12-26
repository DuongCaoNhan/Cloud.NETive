using System.Xml.Linq;

namespace CloudNative.ArchitectureTests;

/// <summary>Central Package Management rules. Never add an allowlist entry to make one of these pass.</summary>
public class PackageGates
{
    /// <summary>Packages no project may reference, each with the reason. Add a row when a decision bans one.</summary>
    private static readonly Dictionary<string, string> s_forbiddenPackages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Microsoft.AspNetCore.OpenApi"] = "Conflicts with Swashbuckle 10 (OpenApi 1.x vs 2.x); use Swashbuckle.",
    };

    /// <summary>Preview versions already central when the gate was added, each with the reason it is allowed.</summary>
    private static readonly Dictionary<string, string> s_knownPreviewPackages = new(StringComparer.OrdinalIgnoreCase)
    {
        // ["Some.Package"] = "Only a preview exists; revisit when it ships (K-row).",
    };

    /// <summary>"Project.csproj|Package" pairs that diverge from the central version, each with the reason.</summary>
    private static readonly Dictionary<string, string> s_knownVersionOverrides = new(StringComparer.OrdinalIgnoreCase)
    {
        // ["Foo.csproj|Some.Package"] = "Needs 2.x for the legacy API; remove when Foo migrates.",
    };

    private sealed record Reference(string Project, string Package, string? Version, string? VersionOverride);

    private static IEnumerable<Reference> References() =>
        from project in RepoLayout.Files("*.csproj")
        from element in XDocument.Load(project).Descendants("PackageReference")
        let package = (string?)element.Attribute("Include") ?? (string?)element.Attribute("Update")
        where package is not null
        select new Reference(
            Path.GetFileName(project),
            package,
            (string?)element.Attribute("Version") ?? element.Element("Version")?.Value,
            (string?)element.Attribute("VersionOverride") ?? element.Element("VersionOverride")?.Value);

    private static Dictionary<string, string> CentralVersions()
    {
        var packages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string file in RepoLayout.Files("Directory.Packages.props"))
        {
            foreach (var element in XDocument.Load(file).Descendants("PackageVersion"))
            {
                string? name = (string?)element.Attribute("Include");
                string? version = (string?)element.Attribute("Version");
                if (name is not null && version is not null)
                {
                    packages[name] = version;
                }
            }
        }

        return packages;
    }

    [Fact]
    public void CentralPackageManagement_MustBe_EnabledAtTheRepoRoot()
    {
        Assert.True(RepoLayout.Exists("Directory.Packages.props"), "Directory.Packages.props must exist at the repo root.");
        string props = RepoLayout.Read("Directory.Packages.props");
        Assert.Contains("<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>", props);
    }

    [Fact]
    public void CentralPackageTransitivePinning_MustStayEnabled()
    {
        string props = RepoLayout.Read("Directory.Packages.props");
        Assert.Contains("<CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>", props);
    }

    [Fact]
    public void PackageReferences_MustNotCarry_AVersion()
    {
        var offenders = References().Where(r => r.Version is not null).Select(r => $"{r.Project}: {r.Package}").ToList();
        Assert.True(offenders.Count == 0,
            "A <PackageReference> must not carry Version= (NU1008); add a <PackageVersion> to Directory.Packages.props:\n" +
            string.Join("\n", offenders));
    }

    [Fact]
    public void PackageReferences_MustHave_ACentralVersion()
    {
        var central = CentralVersions();
        var missing = References()
            .Where(r => r.VersionOverride is null && !central.ContainsKey(r.Package))
            .Select(r => $"{r.Project}: {r.Package}").ToList();
        Assert.True(missing.Count == 0,
            "No <PackageVersion> in Directory.Packages.props for (NU1010):\n" + string.Join("\n", missing));
    }

    [Fact]
    public void NoProject_ShouldReference_ForbiddenPackages()
    {
        var offenders = References().Where(r => s_forbiddenPackages.ContainsKey(r.Package))
            .Select(r => $"{r.Project}: {r.Package} - {s_forbiddenPackages[r.Package]}").ToList();
        Assert.True(offenders.Count == 0, "Forbidden packages are referenced:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void VersionOverrides_MustBe_KnownAndReasoned()
    {
        var found = References().Where(r => r.VersionOverride is not null).Select(r => $"{r.Project}|{r.Package}").ToHashSet();
        var unknown = found.Where(k => !s_knownVersionOverrides.ContainsKey(k)).ToList();
        var stale = s_knownVersionOverrides.Keys.Where(k => !found.Contains(k)).ToList();
        Assert.True(unknown.Count == 0, "VersionOverride without a reasoned entry in KnownVersionOverrides:\n" + string.Join("\n", unknown));
        Assert.True(stale.Count == 0, "KnownVersionOverrides entries that no longer apply; remove them:\n" + string.Join("\n", stale));
    }

    [Fact]
    public void CentralVersions_MustNotBe_PreviewOutsideTheBaseline()
    {
        var central = CentralVersions();
        var previews = central.Where(p => p.Value.Contains('-')).Select(p => p.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unknown = previews.Where(p => !s_knownPreviewPackages.ContainsKey(p)).ToList();
        var stale = s_knownPreviewPackages.Keys.Where(p => !previews.Contains(p)).ToList();
        Assert.True(unknown.Count == 0, "Preview package versions not in KnownPreviewPackages:\n" + string.Join("\n", unknown));
        Assert.True(stale.Count == 0, "KnownPreviewPackages entries that are no longer preview; remove them:\n" + string.Join("\n", stale));
    }
}
