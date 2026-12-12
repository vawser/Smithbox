using SoulsFormats;
using System.Text.RegularExpressions;
using Xunit.Abstractions;

namespace SmithboxTests.GameData;

/// <summary>
/// Save safety: real game files are read and written back unchanged, so opening and saving a file in Smithbox
/// doesn't lose or alter anything. Opt-in (see <see cref="GameDataSource"/>):
/// <c>$env:SMITHBOX_GAME_DATA = "Claude/game_data.txt"; dotnet test --filter Category=GameData</c>
///
/// Two levels, from a survey of every game (Claude/Tools/RoundTripProbe, Claude/Documentation/Release Readiness.md):
/// <list type="bullet">
/// <item>Byte-exact: maps, events, time acts, talk scripts, graphics params and binders write back identical bytes.</item>
/// <item>Same content: text, materials, models and params write back with layout differences only (string pooling,
/// padding, header bookkeeping), so the parsed contents are compared instead.</item>
/// </list>
/// </summary>
[Trait("Category", "GameData")]
public class RoundTripTests
{
    private readonly ITestOutputHelper _output;

    public RoundTripTests(ITestOutputHelper output) => _output = output;

    private static readonly Dictionary<string, string[]> FormatsByGame = new()
    {
        ["ER"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MATBIN", "MTD", "GPARAM", "FLVER", "BINDER", "PARAM"],
        ["NR"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MATBIN", "GPARAM", "FLVER", "BINDER", "PARAM"],
        ["AC6"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MATBIN", "GPARAM", "FLVER", "BINDER", "PARAM"],
        ["SDT"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MTD", "GPARAM", "FLVER", "BINDER", "PARAM"],
        ["DS3"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MTD", "GPARAM", "FLVER", "BINDER", "PARAM"],
        ["DS1R"] = ["MSB", "EMEVD", "FMG", "TAE", "ESD", "MTD", "FLVER", "BINDER", "PARAM"],
        ["DS2S"] = ["MSB"],
    };

    public static IEnumerable<object[]> Cases() =>
        FormatsByGame.SelectMany(g => g.Value.Select(f => new object[] { g.Key, f }));

    [GameDataTheory]
    [MemberData(nameof(Cases))]
    public void GameFile_SavesWithoutChange(string game, string format)
    {
        var folder = GameDataSource.FolderOf(game);
        if (folder == null)
        {
            _output.WriteLine($"Skipped: {GameDataSource.EnvironmentVariable} isn't set, or has no folder for {game}");
            return;
        }

        var fs = GameDataSource.FileSystemOf(game, folder);
        var checkedFiles = 0;

        foreach (var (name, original) in Files(fs, game, format, folder))
        {
            checkedFiles++;
            var written = RoundTrip(game, format, name, original);

            if (written.AsSpan().SequenceEqual(original))
                continue;

            if (IsByteExact(format))
                Assert.Fail($"{name}: written bytes differ from the original ({DescribeDifference(original, written)})");

            var before = Normalise(format, GameDataSource.Content(Parse(game, format, name, original)));
            var after = Normalise(format, GameDataSource.Content(Parse(game, format, name, written)));
            Assert.True(before == after, $"{name}: content changed on save ({DescribeDifference(before, after)})");
        }

        Assert.True(checkedFiles > 0, $"No {format} files found for {game} in {folder}: the archive lookup may be broken");
        _output.WriteLine($"{game} {format}: {checkedFiles} files saved without change");
    }

    private static bool IsByteExact(string format) => format is "MSB" or "EMEVD" or "TAE" or "ESD" or "GPARAM" or "BINDER";

    private static IEnumerable<(string, byte[])> Files(Andre.IO.VFS.VirtualFileSystem fs, string game, string format, string folder) => format switch
    {
        "MSB" => GameDataSource.TopLevel(fs, "/map", @"(?i)\.msb(\.dcx)?$"),
        "EMEVD" => GameDataSource.TopLevel(fs, "/event", @"(?i)\.emevd(\.dcx)?$"),
        "FMG" => GameDataSource.InsideBinders(fs, "/msg", @"(?i)\.msgbnd(\.dcx)?$", ".fmg"),
        "TAE" => GameDataSource.InsideBinders(fs, "/chr", @"(?i)\.anibnd(\.dcx)?$", ".tae"),
        "ESD" => GameDataSource.InsideBinders(fs, "/script/talk", @"(?i)\.talkesdbnd(\.dcx)?$", ".esd"),
        "MATBIN" => GameDataSource.InsideBinders(fs, "/material", @"(?i)\.matbinbnd(\.dcx)?$", ".matbin"),
        "MTD" => GameDataSource.InsideBinders(fs, "/mtd", @"(?i)\.mtdbnd(\.dcx)?$", ".mtd"),
        "GPARAM" => GameDataSource.TopLevel(fs, "/param/drawparam", @"(?i)\.gparam(\.dcx)?$")
            .Concat(GameDataSource.InsideBinders(fs, "/param/drawparam", @"(?i)\.gparambnd(\.dcx)?$", ".gparam")),
        "FLVER" => GameDataSource.InsideBinders(fs, "/parts", @"(?i)\.partsbnd(\.dcx)?$", ".flver"),
        "BINDER" => GameDataSource.TopLevel(fs, "/msg", @"(?i)\.msgbnd(\.dcx)?$")
            .Concat(GameDataSource.TopLevel(fs, "/chr", @"(?i)\.anibnd(\.dcx)?$")),
        "PARAM" => ParamRoundTrip.Files(fs, game, folder),
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
    };

    private static byte[] RoundTrip(string game, string format, string name, byte[] bytes) => format switch
    {
        "MSB" => game switch
        {
            "ER" => MSBE.Read(bytes).Write(),
            "NR" => MSB_NR.Read(bytes).Write(),
            "AC6" => MSB_AC6.Read(bytes).Write(),
            "SDT" => MSBS.Read(bytes).Write(),
            "DS3" => MSB3.Read(bytes).Write(),
            "DS1R" => MSB1.Read(bytes).Write(),
            "DS2S" => MSB2.Read(bytes).Write(),
            _ => throw new ArgumentOutOfRangeException(nameof(game), game, null)
        },
        "EMEVD" => EMEVD.Read(bytes).Write(),
        "FMG" => FMG.Read(bytes).Write(),
        "TAE" => TAE.Read(bytes).Write(),
        "ESD" => ESD.Read(bytes).Write(),
        "MATBIN" => MATBIN.Read(bytes).Write(),
        "MTD" => MTD.Read(bytes).Write(),
        "GPARAM" => GPARAM.Read(bytes).Write(),
        "FLVER" => FLVER2.Read(bytes).Write(),
        "BINDER" => BND4.Is(bytes) ? BND4.Read(bytes).Write() : BND3.Read(bytes).Write(),
        "PARAM" => ParamRoundTrip.Read(game, name, bytes).Write(),
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
    };

    private static object Parse(string game, string format, string name, byte[] bytes) => format switch
    {
        "FMG" => FMG.Read(bytes),
        "MATBIN" => MATBIN.Read(bytes),
        "MTD" => MTD.Read(bytes),
        "FLVER" => FLVER2.Read(bytes),
        "PARAM" => ParamRoundTrip.Content(game, name, bytes),
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "only content-compared formats are parsed")
    };

    /// <summary>
    /// Differences that are layout, not content. FLVER: the writer packs each mesh's vertex buffers together and
    /// renumbers their indices (Nightreign files leave gaps). PARAM: a row with no name and one with an empty name
    /// are the same to the game (DS1R).
    /// </summary>
    private static string Normalise(string format, string content) => format switch
    {
        "FLVER" => Regex.Replace(content, "\"BufferIndex\":\\d+", "\"BufferIndex\":_"),
        "PARAM" => content.Replace("\"Name\":null", "\"Name\":\"\""),
        _ => content
    };

    private static string DescribeDifference(byte[] a, byte[] b)
    {
        var at = 0;
        while (at < Math.Min(a.Length, b.Length) && a[at] == b[at])
            at++;
        return $"{a.Length} vs {b.Length} bytes, first difference at 0x{at:X}";
    }

    private static string DescribeDifference(string a, string b)
    {
        var at = 0;
        while (at < Math.Min(a.Length, b.Length) && a[at] == b[at])
            at++;
        var start = Math.Max(0, at - 60);
        return $"before: …{a.Substring(start, Math.Min(140, a.Length - start))}… after: …{b.Substring(start, Math.Min(140, b.Length - start))}…";
    }
}
