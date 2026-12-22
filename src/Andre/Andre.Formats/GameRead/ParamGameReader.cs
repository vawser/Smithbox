#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>How a game finds a row by its ID</summary>
public enum ParamLookup
{
    /// <summary>In a list it sorts itself, with one entry for each ID (ER 1426D0AC0)</summary>
    Sorted,

    /// <summary>The same, but the list is taken to be as long as the file has rows (DS3 140316CC0, 140E24FF0)</summary>
    SortedFileCount,

    /// <summary>In the rows of the file, which must be in order (DS2S 14003E8F0)</summary>
    FileOrder,
}

/// <summary>
/// Params as the games read them. Elden Ring: 142681790 (copies the file), 1426D0AC0 (sorts the IDs), 140D25B80 (finds a row),
/// 140D25E20 (its data). What the fields of a row mean is not checked: the file doesn't say.
/// Evidence: Claude/Documentation/File Read Rules (ER)/7. Params.md
/// </summary>
public sealed class ParamGameReader : IGameFileReader
{
    public bool Handles(string name, GameFile f) => name.EndsWith(".param", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        name = name[(name.LastIndexOfAny(['/', '\\']) + 1)..];

        if (!f.Has(0, 0x30) || f.U8(0x2C) != 0)
        {
            r.Fatal("PARAM-Format", 0, $"This is not a param of {r.Game.Name}. The game doesn't check this and will likely crash.");
            return;
        }

        var version = f.U8(0x2D) & 0x7F;
        var wide = version >= 4 && (f.U8(0x2E) & 2) != 0 && (version == 4 || f.U8(0x2D) >= 0x80);
        var (at, size) = r.Game.ParamRows ?? (version == 2 ? 0x30 : 0x40, wide ? 24 : 12);

        if (r.Game.ParamRows == null && version is < 2 or > 5)
        {
            r.Add("PARAM-Format", r.Game.ParamsUnused?.IsMatch(name) == true ? GameReadSeverity.Notice : GameReadSeverity.Fatal, 0x2D,
                $"The param has format version {version}, which {r.Game.Name} doesn't know. It would find no rows.");
            return;
        }

        var count = f.U16(0xA);
        var end = at + (long)count * size;

        if (!f.Has(at, (long)count * size))
        {
            r.Fatal("PARAM-Rows", 0xA, $"The param says it has {count} rows, but they do not fit in the file.");
            return;
        }

        // Older versions have the type in the header itself
        if (r.Game.ParamRows == null && version == 5)
        {
            var type = f.U8(0x2D) >= 0x80 && wide ? f.I64(0x10) : f.U32(0xC);
            if (type == 0 || !f.Has(type, 1))
                r.Add("PARAM-Type", r.Game.ParamTypeChecked ? GameReadSeverity.Notice : GameReadSeverity.Fatal, 0x10,
                    "The name of the param's type is missing. " + (r.Game.ParamTypeChecked ? "The game notices, and some of its own have none." : "The game uses it without checking and will likely crash."));
        }

        // The game's own params have them too: lists with several rows for one ID, or mistakes
        var shared = r.Game.ParamIdsAreShared || r.Game.ParamsWithSharedIds?.IsMatch(name) == true ? GameReadSeverity.Notice : GameReadSeverity.Wrong;
        var first = new Dictionary<uint, int>(count);
        long last = -1;

        for (var i = 0; i < count; i++)
        {
            var row = at + (long)i * size;
            var id = f.U32(row);                                            // Compared unsigned
            var data = size == 24 ? f.I64(row + 8) : f.U32(row + 4);

            if (data < end || !f.Has(data, 1))
                r.Fatal("PARAM-RowData", row, $"Row {(int)id} has its data outside the file. The game doesn't check this and will likely crash when it uses the row.");

            if (!first.TryAdd(id, i))
                r.Add("PARAM-SharedId", shared, row, $"Two rows have the ID {(int)id}. " + (r.Game.ParamLookup switch
                {
                    ParamLookup.Sorted => "The game only finds the first of them.",
                    ParamLookup.SortedFileCount => "The game only finds the first of them, and may not find rows with high IDs.",
                    _ => "The game only finds one of them.",
                }));
            else if (r.Game.ParamLookup == ParamLookup.FileOrder && id < last)
                r.Wrong("PARAM-Order", row, $"Row {(int)id} comes after row {(int)last}. The game needs the rows in order of ID, and may not find this one or others.");

            last = id;
        }
    }
}
