using Andre.IO.VFS;
using SoulsFormats;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using Game = Andre.Core.Game;

namespace SmithboxTests.GameData;

/// <summary>
/// Real game files for the round-trip tests. Opt-in, because opening the archives takes minutes: set
/// <c>SMITHBOX_GAME_DATA</c> to a game-locations file (lines like <c>ER: "F:\...\ELDEN RING\Game"</c>, the format of
/// Claude/game_data.txt; a relative path is taken from the repository root). Without it, the tests return at once.
/// </summary>
/// <summary>
/// A theory that needs game data. Without <see cref="GameDataSource.EnvironmentVariable"/> set it is reported as
/// skipped: the tests used to return early, which showed as passed, so a run without game data looked green while
/// checking nothing.
/// </summary>
public sealed class GameDataTheoryAttribute : TheoryAttribute
{
    public GameDataTheoryAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(GameDataSource.EnvironmentVariable)))
            Skip = $"Game data isn't configured: set {GameDataSource.EnvironmentVariable} to a game locations file";
    }
}

internal static class GameDataSource
{
    public const string EnvironmentVariable = "SMITHBOX_GAME_DATA";

    /// <summary>Files (or binders) sampled per format and game, and files taken from each binder</summary>
    public const int SampleFiles = 3, SampleInner = 3;

    private static readonly Lazy<Dictionary<string, string>?> Folders = new(ReadFolders);
    private static readonly ConcurrentDictionary<string, Lazy<VirtualFileSystem>> FileSystems = new();

    public static readonly Dictionary<string, Game> Games = new()
    {
        ["ER"] = Game.ER, ["NR"] = Game.NR, ["AC6"] = Game.AC6, ["SDT"] = Game.SDT,
        ["DS3"] = Game.DS3, ["DS1R"] = Game.DS1R, ["DS2S"] = Game.DS2S,
    };

    /// <summary>The game's folder, or null when game data isn't configured or this game isn't installed</summary>
    public static string? FolderOf(string game) =>
        Folders.Value != null && Folders.Value.TryGetValue(game, out var folder) && Directory.Exists(folder) ? folder : null;

    private static Dictionary<string, string>? ReadFolders()
    {
        var file = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (string.IsNullOrWhiteSpace(file))
            return null;

        if (!Path.IsPathRooted(file))
            file = Path.GetFullPath(Path.Combine(TestPaths.TestProjectFolder, "..", "..", file));

        if (!File.Exists(file))
            return null;

        return File.ReadAllLines(file)
            .Select(l => l.Split(':', 2))
            .Where(p => p.Length == 2)
            .ToDictionary(p => p[0].Trim(), p => p[1].Trim().Trim('"').Trim());
    }

    /// <summary>The game's archives plus its loose files, opened once per test run</summary>
    public static VirtualFileSystem FileSystemOf(string game, string folder) =>
        FileSystems.GetOrAdd(game, _ => new Lazy<VirtualFileSystem>(() =>
        {
            CopyOodle(folder);
            var dictionaries = Path.Combine(TestPaths.AssetsFolder, "UXM Dictionaries");
            return new CompundVirtualFileSystem([
                ArchiveBinderVirtualFileSystem.FromGameFolder(folder, Games[game], dictionaries),
                new RealVirtualFileSystem(folder, false)]);
        })).Value;

    /// <summary>Oodle isn't shipped: copied from the game folder next to the tests, as OodleSetup does for the app</summary>
    private static void CopyOodle(string folder)
    {
        foreach (var dll in Directory.EnumerateFiles(folder, "oo2core_*_win64.dll"))
        {
            var target = Path.Combine(AppContext.BaseDirectory, Path.GetFileName(dll));
            if (!File.Exists(target))
                File.Copy(dll, target); // never overwritten: a loaded copy is locked
        }
    }

    public static List<string> Find(VirtualFileSystem fs, string dir, string regex)
    {
        try
        {
            return fs.GetFileNamesMatchingRecursive(dir, regex).Select(p => p.Replace('\\', '/'))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
        }
        catch (DirectoryNotFoundException)
        {
            return new List<string>();
        }
    }

    /// <summary>A file's bytes, decompressed</summary>
    public static byte[] Load(VirtualFileSystem fs, string path)
    {
        var raw = fs.ReadFile(path)!.Value.ToArray();
        return DCX.Is(raw) ? DCX.Decompress(raw, out _) : raw;
    }

    /// <summary>The first sampled files matching the pattern, decompressed</summary>
    public static IEnumerable<(string Name, byte[] Bytes)> TopLevel(VirtualFileSystem fs, string dir, string regex) =>
        Find(fs, dir, regex).Take(SampleFiles).Select(p => (p, Load(fs, p)));

    /// <summary>Files with this extension inside the first sampled binders, decompressed</summary>
    public static IEnumerable<(string Name, byte[] Bytes)> InsideBinders(VirtualFileSystem fs, string dir, string binderRegex, string extension)
    {
        foreach (var path in Find(fs, dir, binderRegex).Take(SampleFiles))
        {
            var data = Load(fs, path);
            IBinder? binder = BND4.Is(data) ? BND4.Read(data) : BND3.Is(data) ? BND3.Read(data) : null;
            if (binder == null)
                continue;

            foreach (var file in binder.Files.Where(f => f.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)).Take(SampleInner))
            {
                var bytes = file.Bytes.ToArray();
                yield return ($"{path}|{file.Name}", DCX.Is(bytes) ? DCX.Decompress(bytes, out _) : bytes);
            }
        }
    }

    private static readonly JsonSerializerOptions ContentOptions = new()
    {
        IncludeFields = true,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
        MaxDepth = 256,
    };

    /// <summary>Every public field and property, as JSON: two files with the same content give the same text</summary>
    public static string Content(object parsed) => JsonSerializer.Serialize(parsed, ContentOptions);
}
