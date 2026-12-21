using SoulsFormats;
using Xunit.Abstractions;

namespace SmithboxTests.GameData;

/// <summary>
/// Background saves serialize a file without compression on the UI thread, then compress the bytes on a worker
/// (BackgroundSave). That has to give the same file as writing it compressed in one step, as they did before.
/// </summary>
[Trait("Category", "GameData")]
public class SplitSaveTests(ITestOutputHelper output)
{
    [GameDataTheory]
    [InlineData("ER")]
    [InlineData("SDT")]
    [InlineData("DS3")]
    public void CompressingAfterwards_GivesTheSameFile(string game)
    {
        var folder = GameDataSource.FolderOf(game);
        if (folder == null)
        {
            output.WriteLine($"No folder for {game} in the game data file");
            return;
        }

        var fs = GameDataSource.FileSystemOf(game, folder);

        // Fresh copies: writing can change the object
        var msbPath = GameDataSource.Find(fs, "map/mapstudio", @".*\.msb\.dcx$").First();
        var msbRaw = fs.ReadFile(msbPath)!.Value.ToArray();
        DCX.Decompress(msbRaw, out var msbType);
        ISoulsFile Msb() => game == "ER" ? MSBE.Read(msbRaw) : game == "SDT" ? MSBS.Read(msbRaw) : MSB3.Read(msbRaw);

        Assert.True(Msb().Write(msbType).AsSpan().SequenceEqual(DCX.Compress(Msb().Write(DCX.Type.None), msbType)), msbPath);

        var msgPath = GameDataSource.Find(fs, "msg/engus", @".*\.msgbnd\.dcx$").First();
        var msgRaw = fs.ReadFile(msgPath)!.Value.ToArray();
        DCX.Decompress(msgRaw, out var msgType);

        Assert.True(BND4.Read(msgRaw).Write(msgType).AsSpan().SequenceEqual(DCX.Compress(BND4.Read(msgRaw).Write(DCX.Type.None), msgType)), msgPath);
        output.WriteLine($"{msbPath}, {msgPath}: same bytes");

        // The Lua, ESD, EMEVD and Material editors' files
        foreach (var (dir, regex) in new[] { ("script", @".*\.luabnd\.dcx$"), ("script/talk", @".*\.talkesdbnd\.dcx$"),
            ("event", @".*\.emevd\.dcx$"), ("mtd", @".*\.mtdbnd\.dcx$") })
        {
            var path = GameDataSource.Find(fs, dir, regex).First();
            var raw = fs.ReadFile(path)!.Value.ToArray();
            DCX.Decompress(raw, out var type);
            ISoulsFile Read() => path.Contains(".emevd") ? EMEVD.Read(raw) : BND4.Read(raw);

            Assert.True(Read().Write(type).AsSpan().SequenceEqual(DCX.Compress(Read().Write(DCX.Type.None), type)), path);
            output.WriteLine($"{path}: same bytes");
        }
    }
}
