using Andre.Formats;
using Andre.IO.VFS;
using SoulsFormats;
using System.Collections.Concurrent;
using System.Text.Json;

namespace SmithboxTests.GameData;

/// <summary>
/// Params as the Param Editor loads them (ParamBank.LoadParamFromBinder): Smithbox's <see cref="Param"/>, the
/// version-aware paramdefs from Smithbox.Data, and "Param Type Info.json" for the DS3/SDT/AC6 params whose type is
/// missing or stale in the game files.
/// </summary>
internal static class ParamRoundTrip
{
    private const int SampleParams = 12;

    private sealed record GameDefs(Dictionary<string, PARAMDEF> Defs, Dictionary<string, string> TypeMapping, HashSet<string> TypeExceptions);

    private static readonly ConcurrentDictionary<string, Lazy<GameDefs>> DefsByGame = new();

    public static IEnumerable<(string Name, byte[] Bytes)> Files(VirtualFileSystem fs, string game, string folder)
    {
        var binder = Regulation(fs, game, folder);
        if (binder == null)
            yield break;

        foreach (var file in binder.Files.Where(f => f.Name.EndsWith(".param", StringComparison.OrdinalIgnoreCase)).Take(SampleParams))
            yield return (file.Name, file.Bytes.ToArray());
    }

    /// <summary>The game's params: regulation.bin (encrypted from DS2 on), DS3's Data0.bdt, or the gameparam binder</summary>
    private static IBinder? Regulation(VirtualFileSystem fs, string game, string folder)
    {
        var regulation = Path.Combine(folder, "regulation.bin");
        if (File.Exists(regulation))
        {
            switch (game)
            {
                case "ER": return SFUtil.DecryptERRegulation(regulation);
                case "NR": return SFUtil.DecryptNightreignRegulation(regulation);
                case "AC6": return SFUtil.DecryptAC6Regulation(regulation);
                case "DS2S": return SFUtil.DecryptDS2Regulation(regulation);
            }
        }

        var data0 = Path.Combine(folder, "Data0.bdt");
        if (game == "DS3" && File.Exists(data0))
            return SFUtil.DecryptDS3Regulation(data0);

        var path = GameDataSource.Find(fs, "/param/gameparam", @"(?i)gameparam.*\.parambnd(\.dcx)?$").FirstOrDefault();
        if (path == null)
            return null;

        var data = GameDataSource.Load(fs, path);
        return BND4.Is(data) ? BND4.Read(data) : BND3.Read(data);
    }

    public static Param Read(string game, string fileName, byte[] bytes)
    {
        var defs = DefsByGame.GetOrAdd(game, g => new Lazy<GameDefs>(() => LoadDefs(g))).Value;
        var param = Param.ReadIgnoreCompression(bytes);
        var paramName = Path.GetFileNameWithoutExtension(fileName.Replace('\\', '/'));

        if (game is "DS3" or "SDT" or "AC6"
            && (string.IsNullOrEmpty(param.ParamType) || !defs.Defs.ContainsKey(param.ParamType) || defs.TypeExceptions.Contains(paramName))
            && defs.TypeMapping.TryGetValue(paramName, out var tentative))
        {
            param.ParamType = tentative;
        }

        if (param.ParamType == null || !defs.Defs.TryGetValue(param.ParamType, out var def))
            throw new InvalidOperationException($"{paramName}: no paramdef for {param.ParamType} in Smithbox.Data");

        param.ApplyParamdef(def, ulong.MaxValue, paramName);
        return param;
    }

    /// <summary>Every row's ID, name and cell values</summary>
    public static object Content(string game, string fileName, byte[] bytes)
    {
        var param = Read(game, fileName, bytes);
        return param.Rows.Select(r => new
        {
            r.ID,
            r.Name,
            Cells = param.Columns.Select(c => r[c].Value is byte[] array ? Convert.ToHexString(array) : r[c].Value?.ToString()).ToList()
        }).ToList();
    }

    private static GameDefs LoadDefs(string game)
    {
        var gameFolder = Path.Combine(TestPaths.AssetsFolder, "PARAM", game);

        var defs = new Dictionary<string, PARAMDEF>();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(gameFolder, "Defs"), "*.xml"))
        {
            var def = PARAMDEF.XmlDeserialize(file, true);
            defs.TryAdd(def.ParamType, def);
        }

        var mapping = new Dictionary<string, string>();
        var exceptions = new HashSet<string>();
        var typeInfo = Path.Combine(gameFolder, "Param Type Info.json");
        if (File.Exists(typeInfo))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(typeInfo));
            if (doc.RootElement.TryGetProperty("Mapping", out var m))
                foreach (var p in m.EnumerateObject())
                    mapping[p.Name] = p.Value.GetString()!;
            if (doc.RootElement.TryGetProperty("Exceptions", out var e))
                foreach (var name in e.EnumerateArray())
                    exceptions.Add(name.GetString()!);
        }

        return new GameDefs(defs, mapping, exceptions);
    }
}
