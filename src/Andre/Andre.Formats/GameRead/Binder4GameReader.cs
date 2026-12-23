#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// The archive header shared by BND4 files and the BHD half of a BHD/BDT pair, as DLBinder4 reads it (141ECCBE0).
/// Always little endian, whatever the header says.
/// </summary>
internal static class Binder4
{
    public const uint Bnd4 = 0x34444E42, Bhf4 = 0x34464842;

    public readonly record struct Entry(long Offset, byte Flags, long Size, long Data, uint? Id, string? Name)
    {
        /// <summary>The file's name without its folder, for messages</summary>
        public string Label => Name is { } n ? n[(n.LastIndexOfAny(['\\', '/']) + 1)..] : $"File {Id}";
    }

    /// <summary>Checks what both kinds share, and gives the entries back (null when they cannot be read)</summary>
    public static List<Entry>? Check(GameFile f, GameReadReport report, bool namesLookedUp)
    {
        if (f.U8(4) != 0 || f.U8(5) != 0)                                // 141ECCCAE
        {
            report.Fatal("BND-Closed", 4, "Bytes 4 and 5 of the archive header must be 0. The game refuses to open this archive.");
            return null;
        }

        long count = f.U32(0xC), stride = f.I64(0x20);
        var format = f.U8(0x31);
        bool ids = (format & 0x40) != 0, names = (format & 0x30) != 0, longOffsets = (format & 8) != 0, sizes = (format & 4) != 0;
        // 141F34D70: where each field of an entry is depends only on the format byte
        var dataAt = sizes ? 0x18 : 0x10;
        var idAt = dataAt + (longOffsets ? 8 : 4);
        var nameAt = idAt + (ids ? 4 : 0);
        var need = nameAt + (names ? 4 : 0);
        if (count == 0) return [];
        if (stride < need)
        {
            report.Fatal("BND-EntrySize", 0x20, $"The archive says each file entry takes 0x{stride:X} bytes, but its format (0x{format:X2}) needs 0x{need:X}. The game would read parts of other entries.");
            return null;
        }
        if (stride != need)
            report.Notice("BND-EntrySize", 0x20, $"Each file entry takes 0x{stride:X} bytes, more than the 0x{need:X} its format needs. The game skips the rest.");
        if (!f.Has(0x40, count * stride))                                // 141ED0280: entries are always at 0x40
        {
            report.Fatal("BND-Entries", 0xC, $"The archive says it holds {count} files, but their entries do not fit in it.");
            return null;
        }
        if (f.I64(0x10) != 0x40)
            report.Notice("BND-HeaderSize", 0x10, $"The header size is 0x{f.I64(0x10):X}. The game ignores this and always reads the entries from 0x40.");
        if (!ids && !report.Game.BinderNames)                            // 141ECD2D0 returns -5
            report.Wrong("BND-Format", 0x31, "The archive has no file IDs. The game picks most files inside models and animation archives by ID, so it finds none.");
        if (report.Game.BinderNames)                                     // DS2 140912290 takes names of either kind
        {
            if (!names) report.Wrong("BND-Format", 0x31, "The archive has no file names. The game picks the files in it by name, so it finds none.");
        }
        else if (!names || f.U8(0x30) == 0)                              // 141ED05C0 gives no name
            report.Notice("BND-Format", 0x30, "The archive has no Unicode file names. Where the game looks its files up by name, it finds none."); // As in the game's own aipbnd files
        if (f.U8(9) != 0)
            report.Fatal("BND-Endian", 9, "The archive is written in big-endian order (console files). The game reads every archive as little endian, so all values are garbage.");

        var entries = new List<Entry>((int)count);
        for (var i = 0L; i < count; i++)
        {
            var e = 0x40 + i * stride;
            string? name = null;
            if (names)
            {
                var at = f.U32(e + nameAt);
                if (at == 0) report.Wrong("BND-Format", e + nameAt, $"File {i} has no name. The game would read the archive header as its name.");
                else name = f.U8(0x30) != 0 ? f.Utf16(at) : f.Ascii(at);
            }
            entries.Add(new Entry(e, f.U8(e), f.I64(e + 8), longOffsets ? f.I64(e + dataAt) : f.U32(e + dataAt), ids ? f.U32(e + idAt) : null, name));
        }
        CheckHashes(f, report, entries, namesLookedUp);
        return entries;
    }

    /// <summary>141ECB2C0: only A to Z are lowered</summary>
    private static uint Hash(string name)
    {
        uint h = 0;
        if (name.Length == 0 || name[0] is not ('/' or '\\')) h = '/';
        foreach (var c in name) h = h * 37 + (c is >= 'A' and <= 'Z' ? (uint)(c + 32) : c == '\\' ? '/' : c);
        return h;
    }

    private static void CheckHashes(GameFile f, GameReadReport report, List<Entry> entries, bool namesLookedUp)
    {
        if ((f.U8(0x32) & 4) == 0) return;                               // 141ECCCC4
        var table = f.I64(0x38);
        // Read as soon as the archive is opened, whether or not a name is ever looked up (141ECCDAA)
        if (table < 0x40 || !f.Has(table, 0x10) || f.I64(table) < 0x40 || !f.Has(f.I64(table), entries.Count * 8L))
        {
            report.Fatal("BND-HashTable", 0x38, "The archive says it has a name lookup table, but it points at the wrong place. The game reads it when it opens the archive.");
            return;
        }
        long buckets = table + f.U8(table + 0xC), slots = f.I64(table), bucketCount = f.U32(table + 8);
        if (bucketCount == 0 || !f.Has(buckets, bucketCount * 8))
        {
            report.Fatal("BND-HashTable", table + 8, $"The name lookup table has {bucketCount} groups, which the game cannot use. Looking up a file by name would crash.");
            return;
        }

        // 141ECE250, 141ECE770. Only archives the game opens as a folder are searched by name
        var severity = namesLookedUp ? GameReadSeverity.Wrong : GameReadSeverity.Notice;
        for (var i = 0; i < entries.Count; i++)
        {
            if (entries[i].Name is not { } name) continue;
            var hash = Hash(name);
            var bucket = buckets + hash % bucketCount * 8;
            long inBucket = f.U32(bucket), first = f.U32(bucket + 4);
            if (first + inBucket > entries.Count)
            {
                report.Fatal("BND-HashTable", bucket, "A group in the name lookup table points past its end. The game would read outside the table.");
                return;
            }
            var found = false;
            for (var k = first; k < first + inBucket && !found; k++)
                found = f.U32(slots + k * 8) == hash && f.U32(slots + k * 8 + 4) == i;
            if (!found)
                report.Add("BND-HashName", severity, entries[i].Offset, $"{name} is not in the name lookup table under the number the game works out for it. Looking it up by name fails.");
        }
    }
}

/// <summary>A BND4 archive: header, entries and data in one file</summary>
public sealed class Bnd4GameReader : IGameFileReader
{
    // Archives the game searches by ID, halving the list each time (141ECD2D0). The other loaders walk through all files.
    private static readonly string[] SearchedById = [".anibnd", ".behbnd", ".mapbnd", ".geombnd", ".nvmhktbnd"];

    private static bool Ends(string name, string end) => name.EndsWith(end, StringComparison.OrdinalIgnoreCase);

    public bool Handles(string name, GameFile file) => file.Length >= 4 && file.U32(0) is Binder4.Bnd4 or Binder3.Bnd3 && !Ends(name, "tpfbhd") || Ends(name, "bnd");

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (report.Game.FirstGeneration)
        {
            Binder3.CheckArchive(name, file, report);
            return;
        }
        if (file.Length < 0x40 || file.U32(0) != Binder4.Bnd4)           // 141ECCC79: -2
        {
            report.Fatal("BND-Magic", 0, "This is not a BND4 archive. The game refuses it.");
            return;
        }
        if (Binder4.Check(file, report, namesLookedUp: false) is not { } entries) return;

        foreach (var e in entries)
        {
            var label = e.Label;
            if ((e.Flags & 0x40) == 0 && !report.Game.BinderNames)    // 141ED0170 returns null. DS2 14092B610 does not look
                report.Fatal("BND-NoData", e.Offset, $"{label} is marked as having no data (flags 0x{e.Flags:X2}), so the game gets nothing when it opens it.");
            else if (!file.Has(e.Data, e.Size))
                report.Fatal("BND-Data", e.Offset, $"{label} (0x{e.Size:X} bytes at 0x{e.Data:X}) is outside the archive.");
            if ((e.Flags & 0x80) != 0 && !report.Game.BinderNames) // 141ED0420: loaders take the stored bytes as they are. DS2 140AF780C unpacks them
                report.Wrong("BND-Compressed", e.Offset, $"{label} is compressed inside the archive. The game passes it on without unpacking it, so it cannot be read.");
        }
        if (report.Game.BinderNames) CheckModelName(name, entries, report);
        else CheckIds(name, entries, report);

        if (report.Game.Cutscenes != null && (Ends(name, ".cutscenebnd") || Ends(name, ".remobnd"))) CutsceneGameReader.CheckArchive(name, file, entries, report);
    }

    /// <summary>DS2 1402FB1F0: asks for the archive's own name with .flv, whatever the case (140C2F418), and gives up without it</summary>
    private static void CheckModelName(string name, List<Binder4.Entry> entries, GameReadReport report)
    {
        if (!Ends(name, ".bnd")) return;
        var own = name[(name.LastIndexOfAny(['\\', '/']) + 1)..^4] + ".flv";
        var models = entries.Where(e => e.Name is { } n && Ends(n, ".flv")).ToList();
        if (models.Count > 0 && !models.Any(e => own.Equals(e.Name, StringComparison.OrdinalIgnoreCase)))
            report.Wrong("BND-ModelName", models[0].Offset, $"The archive holds {models[0].Label}, but the game looks for {own}, named after the archive. The model will be missing in game.");
    }

    internal static void CheckIds(string name, List<Binder4.Entry> entries, GameReadReport report)
    {
        if (SearchedById.Any(x => Ends(name, x)))
            for (var i = 1; i < entries.Count; i++)
                if (entries[i].Id < entries[i - 1].Id)
                    report.Wrong("BND-IdOrder", entries[i].Offset, $"File ID {entries[i].Id} comes after {entries[i - 1].Id}. The game searches this archive as if the IDs were in rising order, so it can miss files.");

        if (Ends(name, ".nvmhktbnd") && report.Game.Nav is { BinderIds: true })
            foreach (var e in entries)
                if (e.Id is { } id && !NavmeshGameReader.IsBinderId((int)id))
                    report.Wrong("BND-FileId", e.Offset, $"{e.Label} has the ID {id}. The game looks for navmeshes under 10000 to 29999 and 40000 to 43999, so it does not use this one.");

        bool chr = Ends(name, ".chrbnd"), parts = Ends(name, ".partsbnd");
        if (!chr && !parts) return;
        foreach (var e in entries)
        {
            if (e.Id is not { } id || e.Name is null) continue;
            var file = e.Name[(e.Name.LastIndexOfAny(['\\', '/']) + 1)..];
            var type = id / 100;
            // 140205380, 140235880: only the IDs themselves. 1402326A0: ID / 100 is the kind of file, and ID % 100 must be 0 (parts: below 4, 140233450).
            // AC6 14042240E: a character has four places for models, ID % 100
            if (Ends(file, ".flver") && (chr ? id < 200 || id >= 200 + report.Game.ChrModels : type is not (2 or 11) || id % 100 >= 4))
                report.Wrong("BND-FileId", e.Offset, $"{file} has the ID {id}. The game looks for the model under {(chr && report.Game.ChrModels == 1 ? "200" : "200 to 203")}, so it does not load this one.");
            else if (parts && Ends(file, ".tpf") && (type != 1 || id % 100 >= 4))
                report.Wrong("BND-FileId", e.Offset, $"{file} has the ID {id}. The game looks for textures under 100 to 103, so it does not load this one.");
        }
    }
}

/// <summary>The BHD half of a BHD/BDT pair. The BDT is another file, so only what the header says is checked.</summary>
public sealed class Bhf4GameReader : IGameFileReader
{
    public bool Handles(string name, GameFile file) => file.Length >= 4 && file.U32(0) is Binder4.Bhf4 or Binder3.Bhf3 || name.EndsWith("tpfbhd", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (report.Game.FirstGeneration)
        {
            Binder3.CheckHeader(file, report);
            return;
        }
        // DS2 140910AC0 takes either magic, and some of its own headers say BND4
        if (file.Length < 0x40 || file.U32(0) != Binder4.Bhf4 && !(report.Game.BinderNames && file.U32(0) == Binder4.Bnd4))
        {
            report.Fatal("BHD-Magic", 0, "This is not a BHF4 archive header. The game refuses it.");
            return;
        }
        // 140206340 asks for each texture by name, through the mounted archive
        if (Binder4.Check(file, report, namesLookedUp: true) is not { } entries) return;

        CheckRanges(entries, 0x30, report);
    }

    /// <param name="first">Size of the BDT file's header</param>
    internal static void CheckRanges(List<Binder4.Entry> entries, long first, GameReadReport report)
    {
        long lastEnd = 0; Binder4.Entry last = default;
        foreach (var e in entries.Where(e => e.Size > 0).OrderBy(e => e.Data))
        {
            if (e.Data < first || e.Size < 0)
                report.Wrong("BHD-Data", e.Offset, $"{e.Name} starts at 0x{e.Data:X}, inside the header of the BDT file. The game would load the wrong bytes.");
            else if (e.Data < lastEnd && e.Data != last.Data)
                report.Wrong("BHD-Data", e.Offset, $"{e.Name} and {last.Name} overlap in the BDT file, so one of them is damaged.");
            if (e.Data + e.Size > lastEnd) (lastEnd, last) = (e.Data + e.Size, e);
        }
    }
}
