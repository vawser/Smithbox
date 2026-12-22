#nullable enable
using System.Buffers.Binary;
using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// A Havok binary tagfile (TAG0) or type compendium (TCM0), read as eldenring.exe reads it in place: nested sections
/// (1416B5F20, tables 142DBC6B0..142DBC9F0), the type names, bodies and hashes, the item list and the pointer patches.
/// Broken rules go to the report. What could not be read stays empty, and <see cref="Usable" /> is false.
/// </summary>
internal sealed class HkxTagfile : IHkxObjects
{
    public readonly record struct Section(string Id, long Start, long End)
    {
        public long Size => End - Start;
    }

    /// <param name="Type">Index in the type list</param>
    /// <param name="Offset">From the start of DATA</param>
    public readonly record struct Item(int Type, int Kind, int Offset, int Count);

    public sealed class TypeInfo
    {
        public string Name = "";
        public int Parent;
        public int Size = -1;
        public uint? Hash;
        public bool HasParameters;
    }

    private static readonly string[] TagChildren = ["SDKV", "DATA", "TYPE", "INDX", "TCRF", "TCID", "TPAD"];
    private static readonly string[] IndexChildren = ["ITEM", "PTCH"];

    private readonly GameFile file;
    private readonly GameReadReport report;
    private readonly HkxHavok havok;
    private string version = "";

    public bool Usable { get; private set; } = true;
    public bool IsCompendium { get; private set; }

    /// <summary>Made with an older Havok version, so the game converts it, and its objects are not laid out as in the game</summary>
    public bool OtherVersion { get; private set; }

    public Section? Data { get; private set; }
    public Section? TypeSection { get; private set; }

    /// <summary>The compendium a file names (TCRF), or the first ID of a compendium (TCID)</summary>
    public ulong? CompendiumId { get; private set; }

    public List<ulong> CompendiumIds { get; } = [];

    /// <summary>The file's own types (index 0 is the null type), or empty when it only names a compendium</summary>
    public List<TypeInfo> Types { get; private set; } = [];

    public List<Item> Items { get; } = [];
    public long ItemsAt { get; private set; }

    /// <summary>DATA positions which the game turns into pointers</summary>
    public HashSet<int> Patched { get; } = [];

    public long DataStart => Data!.Value.Start;
    public int BaseSize => havok.BaseSize;
    public Item Root => Items[1];
    public long RootAt => ItemsAt + 12;

    public Item? Follow(int at)
    {
        var index = file.I32(DataStart + at);
        if (index == 0) return null; // empty arrays are null pointers too
        if (Patched.Contains(at)) return Items[index];
        // 1416B18A0 only replaces the positions listed in PTCH
        report.Fatal("HKX-PatchMissing", DataStart + at, $"The pointer at 0x{at:X} is not in the pointer list (PTCH), so the game uses the number {index} as an address and crashes.");
        return null;
    }

    // How much there is of each item was checked when the list was read
    public Item Array(int at, int size) => Follow(at) ?? default;

    public HkxTagfile(GameFile file, GameReadReport report)
    {
        this.file = file;
        this.report = report;
        havok = report.Game.Havok;
        Read();
    }

    private void Refuse(string rule, long at, string message)
    {
        Usable = false;
        report.Fatal(rule, at, message);
    }

    private void Read()
    {
        // 1416B3070: "Input does not appear to be a tagfile"
        if (!TryHeader(0, file.Length, "file", out var root, out _)) return;
        IsCompendium = root.Id == "TCM0";

        var top = Children(root, TagChildren);
        if (!Usable) return;

        if (IsCompendium)
        {
            if (top.TryGetValue("TCID", out var ids)) ReadCompendiumIds(ids);
            else Refuse("HKX-SectionMissing", root.Start, "The compendium has no TCID section, so no animation can find it.");
        }

        if (top.TryGetValue("SDKV", out var sdk)) version = Encoding.ASCII.GetString(file.Span(sdk.Start, sdk.Size)).TrimEnd('\0');
        if (top.TryGetValue("DATA", out var data)) Data = data;
        if (top.TryGetValue("TCRF", out var reference)) ReadCompendiumReference(reference);
        if (top.TryGetValue("TYPE", out var types))
        {
            TypeSection = types;
            ReadTypes(types);
        }

        if (!Usable) return;

        if (!IsCompendium)
        {
            // The section loop has no check that a section was there: the parts are simply null when they are used
            if (Data == null) Refuse("HKX-SectionMissing", root.Start, "The file has no DATA section, so the game crashes on it.");
            if (!top.ContainsKey("INDX")) Refuse("HKX-SectionMissing", root.Start, "The file has no INDX section, so the game finds no objects in it.");
            if (TypeSection == null && CompendiumId == null)
                Refuse("HKX-SectionMissing", root.Start, "The file has neither types of its own (TYPE) nor the ID of a compendium (TCRF). The game refuses it.");
        }
        else if (TypeSection == null)
        {
            Refuse("HKX-SectionMissing", root.Start, "The compendium has no TYPE section.");
        }

        if (!Usable || !top.TryGetValue("INDX", out var index)) return;

        // ITEM and PTCH use the data and type tables of the sections already read (1416B1570, 1416B18A0)
        if (Data!.Value.Start > index.Start || (top.TryGetValue("TYPE", out var t) && t.Start > index.Start) ||
            (top.TryGetValue("TCRF", out var c) && c.Start > index.Start))
        {
            Refuse("HKX-SectionOrder", index.Start, "INDX comes before the data or types it refers to. The game reads the sections in file order.");
            return;
        }

        var lists = Children(index, IndexChildren);
        if (!Usable) return;
        if (!lists.TryGetValue("ITEM", out var items))
        {
            Refuse("HKX-SectionMissing", index.Start, "INDX has no ITEM list, so the game finds no objects in the file.");
            return;
        }

        if (lists.TryGetValue("PTCH", out var early) && early.Start < items.Start)
        {
            Refuse("HKX-SectionOrder", early.Start, "PTCH comes before ITEM, whose entries it points at.");
            return;
        }

        ReadItems(items);
        if (Usable && lists.TryGetValue("PTCH", out var patches)) ReadPatches(patches);
    }

    // ---- sections -------------------------------------------------------------------------------------------------

    // 1416B5F20: big-endian size with the header in its low 30 bits, then the name. The two high bits are ignored.
    private bool TryHeader(long at, long end, string parent, out Section section, out long next)
    {
        section = default;
        next = end;
        if (at + 8 > end)
        {
            Refuse("HKX-Section", at, $"{parent} ends in the middle of a section header.");
            return false;
        }

        long size = BinaryPrimitives.ReadUInt32BigEndian(file.Span(at, 4)) & 0x3FFFFFFF;
        var id = Encoding.ASCII.GetString(file.Span(at + 4, 4));
        if (parent == "file" && id is not ("TAG0" or "TCM0"))
        {
            Refuse("HKX-Magic", 0, "The file is not a Havok tagfile (TAG0 or TCM0), the only Havok format the game reads.");
            return false;
        }

        if (size < 8 || at + size > end)
        {
            Refuse("HKX-Section", at, $"Section {id} says it is 0x{size:X} bytes, which does not fit in the {parent}. The game refuses the file.");
            return false;
        }

        section = new Section(id, at + 8, at + size);
        next = at + size;
        return true;
    }

    // 1416B31F0, 1416B3390: a section seen twice or not in the table refuses the file. Order is not checked.
    private Dictionary<string, Section> Children(Section parent, string[] known)
    {
        Dictionary<string, Section> found = [];
        for (var at = parent.Start; at < parent.End;)
        {
            if (!TryHeader(at, parent.End, parent.Id, out var child, out var next)) return found;
            if (System.Array.IndexOf(known, child.Id) < 0)
                Refuse("HKX-SectionUnknown", at, $"Section '{child.Id}' is not one the game knows inside {parent.Id}. It refuses the file.");
            else if (!found.TryAdd(child.Id, child) && !havok.Streamed)
                Refuse("HKX-SectionTwice", at, $"Section {child.Id} is there twice. The game refuses the file.");
            at = next;
        }

        return found;
    }

    // 1416B0830
    private void ReadCompendiumIds(Section s)
    {
        if (s.Size % 8 != 0 || s.Size == 0)
        {
            Refuse("HKX-Compendium", s.Start, "The compendium's ID list (TCID) is not a list of 8-byte IDs.");
            return;
        }

        for (var o = s.Start; o < s.End; o += 8) CompendiumIds.Add((ulong)file.I64(o));
        CompendiumId = CompendiumIds[0];
    }

    // 1416B09B0: the ID, then exactly two pointers which must still be zero ("Buffer already inplace loaded")
    private void ReadCompendiumReference(Section s)
    {
        if (s.Size != 0x18)
        {
            Refuse("HKX-Compendium", s.Start, $"The compendium reference (TCRF) is 0x{s.Size:X} bytes instead of 0x18. The game refuses the file.");
            return;
        }

        CompendiumId = (ulong)file.I64(s.Start);
        if (file.I64(s.Start + 8) != 0 || file.I64(s.Start + 16) != 0)
            Refuse("HKX-Compendium", s.Start + 8, "The compendium reference (TCRF) has values where the game puts its own pointers. The game refuses the file.");
    }

    // ---- types ----------------------------------------------------------------------------------------------------

    private void ReadTypes(Section s)
    {
        var parts = Children(s, havok.TypeSections);
        if (!Usable) return;

        long pointers = 0;
        if (parts.TryGetValue("TPTR", out var tptr))
        {
            // 1416B1DC0
            if (tptr.Size % 8 != 0) Refuse("HKX-TypePointers", tptr.Start, "The type pointer table (TPTR) is not a multiple of 8 bytes. The game's normal loader refuses the file.");
            for (var o = tptr.Start; Usable && o < tptr.End; o += 8)
                if (file.I64(o) != 0) Refuse("HKX-TypePointers", o, "The type pointer table (TPTR) is not empty. The game's normal loader refuses the file as already loaded.");
            pointers = tptr.Size / 8;
        }

        if (!Usable) return;
        if (!parts.TryGetValue("TNA1", out var names) && !parts.TryGetValue("TNAM", out names))
        {
            Refuse("HKX-Types", s.Start, "The TYPE section has no type names (TNA1).");
            return;
        }

        var typeNames = parts.TryGetValue("TSTR", out var tstr) || parts.TryGetValue("TST1", out tstr) ? Strings(tstr) : [];
        var fieldNames = parts.TryGetValue("FSTR", out var fstr) || parts.TryGetValue("FST1", out fstr) ? Strings(fstr) : [];
        ReadNames(names, typeNames);
        if (!Usable) return;

        // SDT 14167E870: the hashes put their types in the table by number, whatever its size
        if (havok.Streamed && pointers < Types.Count && parts.ContainsKey("THSH"))
        {
            Refuse("HKX-TypePointers", s.Start, $"The type pointer table has {pointers} places for {Types.Count} types. The game doesn't check this, and writes past its end.");
            return;
        }

        // 1416B6D36, AC6 141E64F7B: the table is enlarged to the number of types, so it may be smaller but not larger
        if (!havok.Streamed && pointers > Types.Count)
        {
            Refuse("HKX-TypePointers", s.Start, $"The type pointer table has {pointers} places, but the file only has {Types.Count} types. The game's normal loader refuses the file.");
            return;
        }

        if (parts.TryGetValue("TBDY", out var bodies) || parts.TryGetValue("TBOD", out bodies)) ReadBodies(bodies, fieldNames.Count);
        if (Usable && parts.TryGetValue("THSH", out var hashes)) ReadHashes(hashes);
    }

    // 1416B7FE0: split at zero bytes. A last string without a terminator is dropped.
    private List<string> Strings(Section s)
    {
        List<string> strings = [];
        var bytes = file.Span(s.Start, s.Size);
        while (bytes.IndexOf((byte)0) is var n and >= 0)
        {
            strings.Add(Encoding.ASCII.GetString(bytes[..n]));
            bytes = bytes[(n + 1)..];
        }

        return strings;
    }

    // 1416B71B0
    private void ReadNames(Section s, List<string> strings)
    {
        var r = new Reader(file, s);
        var count = r.Next();
        if (count < 1 || count > s.Size)
        {
            Refuse("HKX-Types", s.Start, $"The type name list says there are {count} types, more than it has room for. The game refuses the file.");
            return;
        }

        Types = [new TypeInfo { Name = "" }];
        for (var i = 1; i < count; i++)
        {
            var name = r.Next();
            var parameters = r.Next();
            if (r.Bad || name < 0 || name >= strings.Count)
            {
                Refuse("HKX-Types", r.At, $"Type {i} has a name that is not in the string list. The game refuses the file.");
                return;
            }

            Types.Add(new TypeInfo { Name = strings[(int)name], HasParameters = parameters > 0 });
            for (var p = 0; p < parameters; p++)
            {
                var pName = r.Next();
                var isType = pName >= 0 && pName < strings.Count && strings[(int)pName].StartsWith('t');
                var value = r.Next(isType ? int.MaxValue : long.MaxValue); // a 'v' value can be any 64-bit number
                var text = !r.Bad && pName >= 0 && pName < strings.Count ? strings[(int)pName] : "";
                if (text.Length == 0 || text[0] is not ('t' or 'v') || (text[0] == 't' && (value < 0 || value >= count)))
                {
                    Refuse("HKX-Types", r.At, $"Type {i} ({Types[i].Name}) has a broken template parameter. The game refuses the file.");
                    return;
                }
            }
        }
    }

    // 1416B6CA0, 1416B8080, AC6 141E664C0
    private void ReadBodies(Section s, int fieldNames)
    {
        var r = new Reader(file, s);
        HashSet<long> seen = [];
        while (r.At < s.End)
        {
            var id = r.Next();
            if (id == 0) continue; // padding

            var parent = r.Next();
            var optional = r.Next();
            var bad = r.Bad || id < 0 || id >= Types.Count || parent < 0 || parent >= Types.Count || optional is < 0 or > 0xFF || !seen.Add(id);
            if (!bad)
            {
                var type = Types[(int)id];
                type.Parent = (int)parent;
                if ((optional & 1) != 0) r.Next(); // format
                if ((optional & 2) != 0) bad |= !IsType(r.Next()); // subtype
                if ((optional & 4) != 0) r.Next(); // version
                if ((optional & 8) != 0)
                {
                    type.Size = (int)r.Next();
                    r.Next();
                }

                if ((optional & 0x10) != 0) r.Next(); // flags
                if ((optional & 0x20) != 0)
                {
                    var fields = r.Next() & 0xFFFF;
                    for (var f = 0; f < fields && !bad && !r.Bad; f++)
                    {
                        var name = r.Next();
                        // The 2019 build has one more number after the flags of some fields
                        if ((r.Next() & 0x80) != 0 && havok.FieldExtras) r.Next();
                        r.Next();
                        bad |= name < 0 || name >= fieldNames || !IsType(r.Next());
                    }
                }

                if ((optional & 0x40) != 0)
                {
                    var interfaces = r.Next();
                    for (var f = 0; f < interfaces && !bad && !r.Bad; f++)
                    {
                        bad |= !IsType(r.Next());
                        r.Next();
                    }
                }

                // Attributes (0x80) are not decoded: no file of the game has them
                if ((optional & 0x80) != 0) return;
            }

            if (!bad && !r.Bad) continue;
            if (havok.Streamed)
            {
                // SDT 14167C19F
                report.Notice("HKX-Types", r.At, $"The body of type {id} is broken. {report.Game.Name} skips these when it loads the file, but other tools will not open it.");
                return;
            }

            Refuse("HKX-Types", r.At, $"The body of type {id} is broken: a type or name in it does not exist, or it is there twice. The game refuses the file.");
            return;
        }

        bool IsType(long i) => i >= 0 && i < Types.Count;
    }

    // 1416B3EC0: every hash has to be the one of the game's own type of that name. Only the in-place loader has a
    // handler for THSH, TPTR and PTCH (142DBC8F0, 142DBC910, 142DBCA10): after a refusal the game tries a slower
    // loader that converts types, which was not followed.
    private void ReadHashes(Section s)
    {
        var r = new Reader(file, s);
        var count = r.Next();
        if (count < 0 || count > s.Size / 5)
        {
            Refuse("HKX-Types", s.Start, $"The type hash list says it has {count} entries, more than it has room for. The game refuses the file.");
            return;
        }

        for (var i = 0; i < count; i++)
        {
            var id = r.Next();
            var hash = r.Bad || r.At + 4 > s.End ? 0 : file.U32(r.At);
            r.At += 4;
            if (r.Bad || id <= 0 || id >= Types.Count)
            {
                Refuse("HKX-Types", r.At, "The type hash list names a type that does not exist. The game refuses the file.");
                return;
            }

            var type = Types[(int)id];
            type.Hash = hash;
            if (type.HasParameters || !havok.Hashes.TryGetValue(type.Name, out var known) || known == hash) continue;
            if (!havok.OlderVersions.Contains(version))
                Refuse("HKX-TypeHash", r.At - 4, $"{type.Name} has the hash {hash:X8}, but the game's own is {known:X8}: it was made for another Havok version. The game's normal loader refuses the file.");
            else if (!OtherVersion)
            {
                OtherVersion = true;
                report.Notice("HKX-OldVersion", r.At - 4, $"The file was made with Havok {version}, and the game has {havok.Version}. A few of {report.Game.Name}'s own files are like this too, but the game's normal loader refuses them, so it may not play.");
            }
        }
    }

    // ---- items and patches ----------------------------------------------------------------------------------------

    // 1416B1570
    private void ReadItems(Section s)
    {
        if (s.Size % 12 != 0 && !havok.Streamed)
        {
            Refuse("HKX-Items", s.Start, "The item list (ITEM) is not a multiple of 12 bytes. The game refuses the file.");
            return;
        }

        ItemsAt = s.Start;
        var typeCount = TypeCount;
        var data = Data!.Value;
        for (var o = s.Start; o + 12 <= s.End; o += 12)
        {
            var type = file.U32(o);
            var item = new Item((int)(type & 0xFFFFFF), (int)(type >> 28), file.I32(o + 4), file.I32(o + 8));
            Items.Add(item);
            if (Items.Count == 1 || item.Kind == 0) continue;

            // Neither the type nor the position is checked, so a wrong one is a read outside the tables
            if (item.Type == 0 || (typeCount > 0 && item.Type >= typeCount))
                Refuse("HKX-ItemType", o, $"Item {Items.Count - 1} has type {item.Type}, which does not exist. The game doesn't check this and crashes.");
            else if (item.Offset < 0 || item.Count < 0 || item.Offset > data.Size || ItemBytes(item) > data.Size - item.Offset)
                Refuse("HKX-ItemRange", o, $"Item {Items.Count - 1} ({TypeName(item.Type)}, {item.Count} at 0x{item.Offset:X}) goes past the end of the data. The game doesn't check this and reads other memory.");
        }

        if (Items.Count < 2) Refuse("HKX-Items", s.Start, "The item list has no objects.");
    }

    // 1416B18A0: {type, count, positions[count]}. Each position in the data holds an item index, which is replaced by a pointer.
    private void ReadPatches(Section s)
    {
        if (s.Size % 4 != 0)
        {
            Refuse("HKX-Patch", s.Start, "The pointer list (PTCH) is not a multiple of 4 bytes. The game's normal loader refuses the file.");
            return;
        }

        var data = Data!.Value;
        var typeCount = TypeCount;
        var o = s.Start;
        while (o + 8 < s.End)
        {
            var type = file.I32(o);
            long count = file.U32(o + 4);
            if (o + 8 + count * 4 > s.End)
            {
                Refuse("HKX-Patch", o, "A block of the pointer list (PTCH) goes past its end. The game's normal loader refuses the file.");
                return;
            }

            if (type <= 0 || (typeCount > 0 && type >= typeCount))
                Refuse("HKX-Patch", o, $"The pointer list (PTCH) has type {type}, which does not exist. The game doesn't check this and crashes.");

            for (var i = 0; i < count; i++)
            {
                var at = file.I32(o + 8 + i * 4);
                if (at < 0 || at + 8L > data.Size)
                {
                    Refuse("HKX-Patch", o + 8 + i * 4, $"The pointer list (PTCH) names position 0x{at:X}, outside the data. The game would write a pointer there and break other memory.");
                    continue;
                }

                Patched.Add(at);
                var item = file.I32(data.Start + at);
                if (item < 0 || item >= Items.Count)
                    Refuse("HKX-Patch", data.Start + at, $"The pointer at 0x{at:X} names item {item}, but there are {Items.Count}. The game doesn't check this and crashes.");
            }

            o += 8 + count * 4;
        }
    }

    // ---- lookups --------------------------------------------------------------------------------------------------

    private HkxKnownTypes.Compendium? Known =>
        Types.Count == 0 && CompendiumId is { } id ? havok.Compendiums.GetValueOrDefault(id) : null;

    /// <summary>0 when the types are in a compendium that isn't one of the game's own</summary>
    public int TypeCount => Types.Count > 0 ? Types.Count : Known?.Names.Length ?? 0;

    /// <summary>The name of a type, or "" when it isn't known</summary>
    public string TypeName(int type)
    {
        if (Types.Count > 0) return type < Types.Count ? Types[type].Name : "";
        return Known is { } known && type < known.Names.Length ? known.Names[type] : "";
    }

    // A type without a size of its own (a typedef such as hkQsTransform) has its parent's
    private int OwnSize(int type)
    {
        for (var i = 0; i < 16 && type > 0 && type < Types.Count; i++, type = Types[type].Parent)
            if (Types[type].Size >= 0) return Types[type].Size;
        return -1;
    }

    private long ItemBytes(Item item)
    {
        var size = Types.Count > 0 ? OwnSize(item.Type)
            : Known is { } known && item.Type < known.Sizes.Length ? known.Sizes[item.Type] : -1;
        return size > 0 ? (long)size * item.Count : 0;
    }

    /// <summary>
    /// Havok's variable-length numbers (141729FE0), of which the type tables only take those up to 0x7FFFFFFF (1416B4CF0)
    /// </summary>
    private struct Reader(GameFile file, Section section)
    {
        public long At = section.Start;
        public bool Bad;

        public long Next(long most = int.MaxValue)
        {
            if (Bad || At >= section.End) return Fail();
            int b = file.U8(At);
            var (extra, bits) = b switch
            {
                < 0x80 => (0, 7),
                < 0xC0 => (1, 6),
                < 0xE0 => (2, 5),
                < 0xE8 => (3, 3),
                < 0xF0 => (4, 3),
                < 0xF8 => (7, 3),
                0xF8 => (5, 0),
                0xF9 => (8, 0),
                _ => (-1, 0),
            };
            if (extra < 0 || At + 1 + extra > section.End) return Fail();
            ulong value = (uint)(b & ((1 << bits) - 1));
            for (var i = 1; i <= extra; i++) value = value << 8 | file.U8(At + i);
            At += 1 + extra;
            return most == int.MaxValue && value > int.MaxValue ? Fail() : (long)value;
        }

        private long Fail()
        {
            Bad = true;
            At = Math.Max(At, section.End);
            return -1;
        }
    }
}
