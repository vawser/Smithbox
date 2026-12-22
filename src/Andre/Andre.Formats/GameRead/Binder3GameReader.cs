#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// The archives of the first generation, BND3 and the BHF3 half of a BHD/BDT pair, as Dark Souls Remastered reads them
/// (140D9D8E0, 140D9F1F0). Called by the readers for the newer ones, which know the games apart.
/// </summary>
internal static class Binder3
{
    public const uint Bnd3 = 0x33444E42, Bhf3 = 0x33464842;

    public static void CheckArchive(string name, GameFile file, GameReadReport report)
    {
        if (file.Length < 0x20 || file.U32(0) != Bnd3)                   // 140D9D971: -2
        {
            report.Fatal("BND-Magic", 0, "This is not a BND3 archive. The game refuses it.");
            return;
        }
        if (Check(file, report) is not { } entries) return;

        foreach (var e in entries)
        {
            if (!file.Has(e.Data, e.Size))
                report.Fatal("BND-Data", e.Offset, $"{e.Label} (0x{e.Size:X} bytes at 0x{e.Data:X}) is outside the archive.");
            if ((e.Flags & 0x80) != 0)                                   // the loaders take the stored bytes as they are
                report.Wrong("BND-Compressed", e.Offset, $"{e.Label} is compressed inside the archive. The game passes it on without unpacking it, so it cannot be read.");
        }
        Bnd4GameReader.CheckIds(name, entries, report);
    }

    public static void CheckHeader(GameFile file, GameReadReport report)
    {
        if (file.Length < 0x20 || file.U32(0) != Bhf3)
        {
            report.Fatal("BHD-Magic", 0, "This is not a BHF3 archive header. The game refuses it.");
            return;
        }
        if (Check(file, report) is { } entries) Bhf4GameReader.CheckRanges(entries, 0x10, report);
    }

    private static List<Binder4.Entry>? Check(GameFile f, GameReadReport report)
    {
        if (f.U8(0xD) != 0 || f.U8(0xE) != 0)                            // 140D9D9B5: -14
        {
            report.Fatal("BND-Endian", 0xD, "The archive is written in the byte order of console files. The game refuses to open it.");
            return null;
        }

        long count = f.U32(0x10);
        var format = f.U8(0xC);
        bool ids = (format & 0x40) != 0, names = (format & 0x30) != 0, longOffsets = (format & 8) != 0;
        // 140DA5740: the format byte alone decides how long an entry is and where its fields are
        var idAt = longOffsets ? 0x10 : 0xC;
        var nameAt = idAt + (ids ? 4 : 0);
        var stride = nameAt + (names ? 4 : 0) + ((format & 4) != 0 ? 4 : 0);
        if (count == 0) return [];
        if (!f.Has(0x20, count * stride))
        {
            report.Fatal("BND-Entries", 0x10, $"The archive says it holds {count} files, but their entries do not fit in it.");
            return null;
        }
        if (!ids)                                                        // 140D9E090: -5
            report.Wrong("BND-Format", 0xC, "The archive has no file IDs. The game picks most files inside models and animation archives by ID, so it finds none.");
        if (!names)
            report.Notice("BND-Format", 0xC, "The archive has no file names. Where the game looks its files up by name, it finds none.");

        var entries = new List<Binder4.Entry>((int)count);
        for (var i = 0L; i < count; i++)
        {
            var e = 0x20 + i * stride;
            string? name = null;
            if (names)
            {
                var at = f.U32(e + nameAt);
                if (at == 0) report.Wrong("BND-Format", e + nameAt, $"File {i} has no name. The game would read the archive header as its name.");
                else name = f.Ascii(at);
            }
            entries.Add(new Binder4.Entry(e, f.U8(e), f.U32(e + 4), longOffsets ? f.I64(e + 8) : f.U32(e + 8), ids ? f.U32(e + idAt) : null, name));
        }
        return entries;
    }
}

/// <summary>A file in an anibnd</summary>
internal readonly record struct AnibndFile(int Id, long Data, long Size, string Path)
{
    public string Name => Path[(Path.LastIndexOfAny(['\\', '/']) + 1)..];

    /// <summary>BND4 with the fields the newer games' own anibnds have, or any BND3. Others are not for the anibnd readers.</summary>
    public static bool Handles(string name, GameFile file) =>
        name.Contains(".anibnd", StringComparison.OrdinalIgnoreCase) && file.Length >= 0x20 &&
        (file.U32(0) == Binder3.Bnd3 || file.U32(0) == Binder4.Bnd4 && file.Length >= 0x40 && file.U8(0x31) == 0x74 && file.I64(0x20) == 0x24);

    /// <summary>The files, as far as they can be read. The binder's own reader reports the rest.</summary>
    public static List<AnibndFile> Read(GameFile file)
    {
        var files = new List<AnibndFile>();
        if (file.U32(0) == Binder4.Bnd4)
        {
            var count = file.U32(0xC);
            if (!file.Has(0x40, count * 0x24L)) return files;
            for (var i = 0L; i < count; i++)
            {
                var entry = 0x40 + i * 0x24;
                var nameAt = file.U32(entry + 0x20);
                files.Add(new AnibndFile(file.I32(entry + 0x1C), file.U32(entry + 0x18), file.I64(entry + 0x10), file.Has(nameAt, 2) ? file.Utf16(nameAt) : $"File {i}"));
            }
        }
        else
        {
            var format = file.U8(0xC);
            // Every one of the game's own has names and IDs, and 32-bit offsets
            if ((format & 0x78) is not (0x70 or 0x50 or 0x60) || file.U8(0xD) != 0) return files;
            long count = file.U32(0x10), stride = (format & 4) != 0 ? 0x18 : 0x14;
            if (!file.Has(0x20, count * stride)) return files;
            for (var i = 0L; i < count; i++)
            {
                var entry = 0x20 + i * stride;
                var nameAt = file.U32(entry + 0x10);
                files.Add(new AnibndFile(file.I32(entry + 0xC), file.U32(entry + 8), file.U32(entry + 4), file.Has(nameAt, 1) ? file.Ascii(nameAt) : $"File {i}"));
            }
        }
        return files;
    }
}
