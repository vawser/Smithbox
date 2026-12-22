#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// A text file. 1426716F0 copies it and turns the offset at 0x18 into a pointer. Nothing is checked, not even the version. A text is
/// looked up by its ID in the groups by halving the list (142671370), then by its place in the list of offsets.
/// Dark Souls II (140503F70) and Remastered (14053DF10) do the same with 32-bit offsets.
/// </summary>
public sealed class FmgGameReader : IGameFileReader
{
    public bool Handles(string name, GameFile file) => name.EndsWith(".fmg", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        var wide = r.Game.WideFiles;
        long table = wide ? 0x18 : 0x14, groups = wide ? 0x28 : 0x1C, stride = wide ? 0x10 : 0xC, size = wide ? 8 : 4;
        if (!f.Has(0, groups))
        {
            r.Fatal("FMG-Format", 0, "The text file is too short to have a header. The game reads past its end.");
            return;
        }
        if (f.U8(1) != 0 || f.U8(2) != (wide ? 2 : 1))
        {
            r.Fatal("FMG-Format", 1, $"The text file is in the format of another game (version {f.U8(2)}{(f.U8(1) != 0 ? ", console byte order" : "")}). {r.Game.Name} doesn't check this and will likely crash.");
            return;
        }
        if (f.U8(8) == 0)
            r.Wrong("FMG-Encoding", 8, "The text is stored with one or two bytes per letter. The game always reads it as UTF-16, so it shows the wrong letters.");

        long Offset(long at) => wide ? f.I64(at) : f.U32(at);
        long count = f.U32(0xC), texts = Offset(table);
        if (count == 0) return;
        if (!f.Has(groups, count * stride))
        {
            r.Fatal("FMG-Groups", 0xC, $"The file says it has {count} groups of texts, but they do not fit in it.");
            return;
        }
        if (texts == 0)
        {
            r.Fatal("FMG-Texts", table, "The file has no list of texts. The game crashes when it looks one up.");
            return;
        }

        long before = -1;
        for (var i = 0L; i < count; i++)
        {
            var g = groups + i * stride;
            long index = f.I32(g), first = f.U32(g + 4), last = f.U32(g + 8);
            if (first > last || first <= before)
                r.Wrong("FMG-Order", g, $"The texts {(int)first} to {(int)last} are out of order. The game expects rising IDs without repeats, so some texts will be missing.");
            before = Math.Max(before, last);
            if (first > last) continue;

            var n = last - first + 1;
            if (index < 0 || !f.Has(texts + index * size, n * size))
            {
                r.Fatal("FMG-Texts", g, $"The offsets of the texts {(int)first} to {(int)last} are outside the file. The game crashes when it looks one up.");
                continue;
            }
            for (var t = 0L; t < n; t++)
            {
                var at = texts + (index + t) * size;
                var text = Offset(at);
                if (text != 0 && !Ends(f, text))
                    r.Fatal("FMG-Text", at, $"The text {(int)(first + t)} is outside the file, or has no end. The game reads on until it finds one.");
            }
        }
    }

    private static bool Ends(GameFile f, long at)
    {
        for (; f.Has(at, 2); at += 2)
            if (f.U16(at) == 0) return true;
        return false;
    }
}
