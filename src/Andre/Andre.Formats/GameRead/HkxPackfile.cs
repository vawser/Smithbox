#nullable enable
using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>The objects of a Havok file, whichever way the file stores them</summary>
internal interface IHkxObjects
{
    /// <summary>Where the objects start in the file. Every other position is counted from here.</summary>
    long DataStart { get; }

    /// <summary>Size of hkReferencedObject, which every class starts with</summary>
    int BaseSize { get; }

    HkxTagfile.Item Root { get; }

    /// <summary>Where the file says what its first object is, for messages</summary>
    long RootAt { get; }

    string TypeName(int type);

    /// <summary>What the pointer at a position leads to, or null. A pointer the game wouldn't convert is reported.</summary>
    HkxTagfile.Item? Follow(int at);

    /// <summary>The content of the hkArray at a position, empty when it has none</summary>
    /// <param name="size">Bytes in one element</param>
    HkxTagfile.Item Array(int at, int size);
}

/// <summary>
/// A Havok packfile, read as DarkSoulsIII.exe reads it in place: it copies the sections one after another (141570C70,
/// 1415718F0) and turns the positions in three lists into pointers (1415719E0, 141571A50) and classes (141571B00).
/// Nothing is compared with the size of the file. Animations are loaded even if the check for that (141571720) says no.
/// </summary>
internal sealed class HkxPackfile : IHkxObjects
{
    public const uint Magic = 0x57E0E057, Magic2 = 0x10C0C010;
    private const int SectionSize = 0x40;

    /// <param name="Size">Bytes of objects, up to the first list</param>
    private readonly record struct Section(long Start, uint Local, uint Global, uint Virtual, uint Exports, uint End)
    {
        public uint Size => Local;
    }

    private readonly GameFile file;
    private readonly GameReadReport report;
    private readonly List<Section> sections = [];
    private readonly List<string> classes = [""];
    private readonly Dictionary<int, int> pointers = [];
    private readonly Dictionary<int, int> objects = [];
    private int contents;

    public bool Usable { get; private set; } = true;

    /// <summary>Made with another Havok version, so its objects are not laid out as in the game</summary>
    public bool OtherVersion { get; private set; }

    public long DataStart { get; private set; }
    public int BaseSize => report.Game.Havok.BaseSize;
    public HkxTagfile.Item Root { get; private set; }
    public long RootAt => 0x18;

    public HkxPackfile(GameFile file, GameReadReport report)
    {
        this.file = file;
        this.report = report;
        Read();
    }

    private void Refuse(string rule, long at, string message)
    {
        Usable = false;
        report.Fatal(rule, at, message);
    }

    private void Read()
    {
        if (file.Length < 0x40 || file.U32(0) != Magic || file.U32(4) != Magic2)
        {
            Refuse("HKX-Magic", 0, "The file is not a Havok packfile, the only Havok format the game reads."); // 1415717A8, 1415717B1
            return;
        }

        // 1415717BE..14157182B: pointer size, byte order, and how classes are padded
        if (!file.Span(0x10, 4).SequenceEqual((ReadOnlySpan<byte>)[8, 1, 0, 1]))
        {
            Refuse("HKX-Layout", 0x10, $"The file is laid out for another platform ({Convert.ToHexString(file.Span(0x10, 4))}, not 08010001). The game reads its objects from the wrong places.");
            return;
        }

        // 141593AB0: only this one has section headers of 0x40 bytes, after the length at 3E
        if (file.U32(0x0C) != 0x0B)
        {
            Refuse("HKX-PackVersion", 0x0C, $"The packfile format is version {file.U32(0x0C)}. The game looks for the sections of version 11 in another place.");
            return;
        }

        var text = file.Span(0x28, 0x10);
        var length = text.IndexOf((byte)0);
        var version = Encoding.ASCII.GetString(length < 0 ? text : text[..length]);
        if (version != report.Game.Havok.Version) // 1412D53A0: the whole text is compared
        {
            OtherVersion = true;
            report.Notice("HKX-OldVersion", 0x28, $"The file was made with Havok {version}, and the game has {report.Game.Havok.Version}. Its objects were not checked.");
        }

        if (!ReadSections()) return;

        for (var i = 0; i < sections.Count; i++)
        {
            ReadLocal(i);
            ReadGlobal(i);
            ReadVirtual(i);
        }

        if (!Usable) return;

        var root = file.U32(0x1C); // 141570E02: where the contents are
        if (root >= sections[contents].Size)
            Refuse("HKX-Root", 0x1C, $"The first object is said to be at 0x{root:X}, but there are only 0x{sections[contents].Size:X} bytes of objects. The game will likely crash.");
        else Root = Item((int)root);
    }

    private bool ReadSections()
    {
        var count = file.I32(0x14);
        long at = 0x40 + file.U16(0x3E); // 141593AE1
        if (count < 1 || !file.Has(at, (long)count * SectionSize))
        {
            Refuse("HKX-Section", 0x14, $"The file says it has {count} sections, but their headers don't fit in it. The game will likely crash.");
            return false;
        }

        contents = file.I32(0x18);
        if (contents < 0 || contents >= count)
        {
            Refuse("HKX-Section", 0x18, $"The objects are said to be in section {contents}, but there are only {count}. The game never finds them.");
            return false;
        }

        long before = 0; // what the game has copied so far
        for (var i = 0; i < count; i++, at += SectionSize)
        {
            var s = new Section(file.U32(at + 0x14), file.U32(at + 0x18), file.U32(at + 0x1C), file.U32(at + 0x20), file.U32(at + 0x24), file.U32(at + 0x2C));
            if (s.Local > s.Global || s.Global > s.Virtual || s.Virtual > s.Exports || s.Exports > s.End || !file.Has(s.Start, s.End))
            {
                Refuse("HKX-Section", at + 0x14, $"Section {i} ({file.Ascii(at)}) has parts that overlap or go past the end of the file. The game copies what is there in memory and will likely crash.");
                return false;
            }

            // 141570E22: the sections are packed without padding, into a block that is on a multiple of 16
            if (i == contents && before % 16 != 0 && s.Size > 0)
                report.Fatal("HKX-Align", at + 0x14, "The sections before the objects don't fill a multiple of 16 bytes, so in memory the objects are not on one either. The game crashes on the first aligned read.");
            before += s.Local + (long)s.End - s.Exports;
            sections.Add(s);
        }

        DataStart = sections[contents].Start;
        return true;
    }

    // An entry that starts with -1 is only filling, and the ones after it are still read
    private IEnumerable<long> Entries(Section s, uint from, uint to, int size)
    {
        for (long at = from; at + size <= to; at += size)
            if (file.I32(s.Start + at) != -1)
                yield return s.Start + at;
    }

    private bool Source(long entry, Section s, string what)
    {
        var from = file.I32(entry);
        if (from >= 0 && from + 8L <= s.Size) return true;
        Refuse("HKX-Patch", entry, $"The list of {what} has position 0x{from:X}, outside the 0x{s.Size:X} bytes of its section. The game writes there anyway, over something else in memory.");
        return false;
    }

    private void ReadLocal(int index) // 1415719E0
    {
        var s = sections[index];
        foreach (var entry in Entries(s, s.Local, s.Global, 8))
        {
            if (!Source(entry, s, "pointers")) return;
            var to = file.I32(entry + 4);
            if (to < 0 || to > s.Size)
            {
                Refuse("HKX-Patch", entry + 4, $"A pointer leads to 0x{to:X}, outside the 0x{s.Size:X} bytes of its section. The game reads other memory there.");
                return;
            }
            if (index == contents) pointers[file.I32(entry)] = to;
        }
    }

    private void ReadGlobal(int index) // 141571A50
    {
        var s = sections[index];
        foreach (var entry in Entries(s, s.Global, s.Virtual, 12))
        {
            if (!Source(entry, s, "links between objects")) return;
            int target = file.I32(entry + 4), to = file.I32(entry + 8);
            if (target < 0 || target >= sections.Count || to < 0 || to > sections[target].Size)
            {
                Refuse("HKX-Patch", entry + 4, $"A link between objects leads to 0x{to:X} in section {target}, which is not in the file. The game reads other memory there.");
                return;
            }
            if (index != contents) continue;
            if (target != contents)
            {
                Usable = false;
                report.Notice("HKX-Sections", entry + 4, "The objects are spread over several sections, which none of the game's own files do. They were not checked.");
                return;
            }
            pointers[file.I32(entry)] = to;
        }
    }

    private void ReadVirtual(int index) // 141571B00
    {
        var s = sections[index];
        foreach (var entry in Entries(s, s.Virtual, s.Exports, 12))
        {
            if (!Source(entry, s, "objects")) return;
            int target = file.I32(entry + 4), to = file.I32(entry + 8);
            if (target < 0 || target >= sections.Count || to < 0 || to >= sections[target].Size)
            {
                Refuse("HKX-Class", entry + 4, $"The class name of an object is at 0x{to:X} in section {target}, which is not in the file. The game reads other memory there.");
                return;
            }

            var name = file.Ascii(sections[target].Start + to);
            // 141571C15: a class it doesn't find leaves the object without its functions
            if (!OtherVersion && !HkxKnownClasses2014.Names.Contains(name))
                report.Fatal("HKX-Class", entry + 8, $"An object has the class \"{name}\", which the game doesn't have. It will likely crash when it uses the object.");
            if (index != contents) continue;
            var type = classes.IndexOf(name);
            if (type < 0) { type = classes.Count; classes.Add(name); }
            objects[file.I32(entry)] = type;
        }
    }

    private HkxTagfile.Item Item(int at) => new(objects.GetValueOrDefault(at), 1, at, 1);

    public string TypeName(int type) => classes[type];

    public HkxTagfile.Item? Follow(int at)
    {
        if (pointers.TryGetValue(at, out var to)) return Item(to);
        // The place keeps the number that is in the file
        if (file.I64(DataStart + at) is var left && left != 0)
            report.Fatal("HKX-PatchMissing", DataStart + at, $"The pointer at 0x{at:X} is not in the file's lists of pointers, so the game uses the number 0x{left:X} as an address and crashes.");
        return null;
    }

    public HkxTagfile.Item Array(int at, int size)
    {
        var count = file.I32(DataStart + at + 8);
        if (Follow(at) is not { } item)
        {
            if (count != 0)
                report.Fatal("HKX-Items", DataStart + at + 8, $"A list at 0x{at:X} says it has {count} entries, but not where they are. The game crashes when it reads them.");
            return default;
        }
        if (count >= 0 && item.Offset + (long)count * size <= sections[contents].Size) return item with { Count = count };
        report.Fatal("HKX-Items", DataStart + at + 8, $"A list at 0x{at:X} says it has {count} entries, which don't fit in the file. The game reads other memory as entries.");
        return default;
    }
}
