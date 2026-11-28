using System.Reflection;

namespace SmithboxTests;

/// <summary>
/// Source folders the tests read (golden files, Smithbox.Data assets). Taken from the test project's folder, which
/// the build records in the assembly (AssemblyMetadata "TestProjectDir" in Smithbox.Tests.csproj), so the tests work
/// whatever the output folder is, e.g. a CI build with a separate artifacts path.
/// </summary>
internal static class TestPaths
{
    /// <summary>src/Smithbox.Tests</summary>
    public static string TestProjectFolder { get; } = FindTestProjectFolder();

    /// <summary>src/Smithbox.Data</summary>
    public static string DataFolder => Path.GetFullPath(Path.Combine(TestProjectFolder, "..", "Smithbox.Data"));

    /// <summary>src/Smithbox.Data/Assets</summary>
    public static string AssetsFolder => Path.Combine(DataFolder, "Assets");

    private static string FindTestProjectFolder()
    {
        var recorded = typeof(TestPaths).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "TestProjectDir")?.Value;

        if (string.IsNullOrEmpty(recorded) || !File.Exists(Path.Combine(recorded, "Smithbox.Tests.csproj")))
            throw new DirectoryNotFoundException($"The test project folder recorded at build time wasn't found: '{recorded}'");

        return recorded;
    }
}
