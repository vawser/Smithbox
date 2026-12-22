#nullable enable

using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>One kind of entry in a map file, and where its fields are</summary>
/// <param name="Name">The name of the section, by which the game finds it</param>
/// <param name="TypeAt">Where in the entry its type is</param>
/// <param name="Types">How many types the game knows, or 0 if that was not traced</param>
/// <param name="Pointers">Fields the game turns from offsets into pointers when they are not 0</param>
/// <param name="Needed">Those of them it uses without asking whether they are 0</param>
/// <param name="EntityIn">The pointer to the block with the entity ID, or 0</param>
/// <param name="EntityAt">Where in that block the ID is</param>
public sealed record MsbSection(string Name, int TypeAt, int Types, int[] Pointers, int[] Needed, int EntityIn = 0, int EntityAt = 0);

/// <summary>How a game lays out its map files</summary>
/// <param name="ModelAt">Where in a part the index of its model is</param>
/// <param name="EventIn">The pointer in an event to the block that starts with the indexes of a part and a region, or 0</param>
/// <param name="Vectors">Where the position is in a part and in a region: 9 and 6 floats</param>
/// <param name="TreasureType">The event type of treasures, or -1. Their part is in the block <paramref name="TreasureIn"/> points to</param>
public sealed record MsbLayout(MsbSection[] Sections, int ModelAt, int EventIn, (int Part, int Region) Vectors, int TreasureType = -1, int TreasureIn = 0, int TreasureAt = 0)
{
    /// <summary>64-bit offsets and a header. Otherwise 32-bit and none</summary>
    public bool Wide { get; init; } = true;

    /// <summary>UTF-16 names. Otherwise Shift-JIS</summary>
    public bool Utf16 { get; init; } = true;

    /// <summary>Where in a region its shape and the pointer to the size of that shape are</summary>
    public (int Type, int Data) Shape { get; init; } = (0x10, 0x48);

    /// <summary>The type and the model index are smaller in Dark Souls II</summary>
    public bool Small { get; init; }
}

/// <summary>
/// A map file. 140CF92E0 copies it, walks its sections by the offset at the end of each, and finds them by name. It then counts the
/// entries of each type and keeps where the first one is: the entries of a type are read from there on, one after the other.
/// Neither the magic nor any offset is checked. The other games do the same with other fields (<see cref="MsbLayout"/>).
/// </summary>
public sealed class MsbGameReader : IGameFileReader
{
    private const string Models = "MODEL_PARAM_ST", Events = "EVENT_PARAM_ST", Regions = "POINT_PARAM_ST", Parts = "PARTS_PARAM_ST";

    public bool Handles(string name, GameFile file) => name.EndsWith(".msb", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Msb is not { } layout) return;

        int w = layout.Wide ? 8 : 4, list = layout.Wide ? 0x10 : 0xC;
        long Var(long at) => layout.Wide ? f.I64(at) : f.U32(at);

        var isMsb = f.Has(0, 0x10) && f.U32(0) == 0x2042534D;             // "MSB "
        if (isMsb != layout.Wide || !f.Has(0, 0x10))
        {
            r.Fatal("MSB-Format", 0, $"This is not a map file of {r.Game.Name}. The game doesn't check this and will likely crash.");
            return;
        }

        var found = new Dictionary<string, (long At, long Count)>();
        var seen = new HashSet<long>();
        for (var at = layout.Wide ? f.U32(8) : 0L; ;)
        {
            if (!f.Has(at, list + w) || !seen.Add(at))
            {
                r.Fatal("MSB-Sections", at, "The list of sections runs in a circle or leaves the file.");
                return;
            }
            var count = (long)f.I32(at + (layout.Wide ? 4 : 8)) - 1;       // The last one is where the next section is
            if (count < 0 || !f.Has(at + list, (count + 1) * w))
            {
                r.Fatal("MSB-Sections", at, $"A section says it has {count} entries, but they do not fit in the file.");
                return;
            }
            if (Text(f, Var(at + (layout.Wide ? 8 : 4)), layout.Utf16) is not { } title)
            {
                r.Fatal("MSB-Sections", at, "The name of a section is outside the file.");
                return;
            }
            found[title] = (at, count);                                   // Of two with the same name, the game keeps the last
            if ((at = Var(at + list + count * w)) == 0) break;
        }

        long Count(string section) => found.TryGetValue(section, out var s) ? s.Count : 0;
        foreach (var section in new[] { Models, Regions, Parts })         // 140CF26D0, 140CF8F00, 140CF8BD0
            if (!found.ContainsKey(section))
                r.Fatal("MSB-Missing", 0, $"The section {section} is missing. The game uses it without checking.");
        if (!found.ContainsKey(Events))
            r.Wrong("MSB-Missing", 0, $"The section {Events} is missing, so the map has no events.");

        foreach (var section in layout.Sections)
        {
            if (!found.TryGetValue(section.Name, out var s)) continue;

            var last = int.MinValue;
            var types = new HashSet<int>();
            var ids = new Dictionary<(int Type, uint Id), string>();
            for (var i = 0L; i < s.Count; i++)
            {
                var e = Var(s.At + list + i * w);
                if (e == 0 || !f.Has(e, section.Pointers.Max() + w) || !f.Has(e, section.TypeAt + 4))
                {
                    r.Fatal("MSB-Entry", s.At + list + i * w, $"Entry {i} of {section.Name} is outside the file.");
                    continue;
                }
                var title = Text(f, Var(e) + e, layout.Utf16);
                if (title == null)
                {
                    r.Fatal("MSB-Name", e, $"The name of entry {i} of {section.Name} is outside the file.");
                    continue;
                }
                var what = $"{title} ({section.Name} {i})";

                var broken = false;
                foreach (var p in section.Pointers)
                {
                    var to = Var(e + p);
                    if (to != 0 && !f.Has(e + to, 4))
                    {
                        r.Fatal("MSB-Pointer", e + p, $"{what} points to data outside the file (field 0x{p:X}).");
                        broken = true;
                    }
                    else if (to == 0 && section.Needed.Contains(p))
                    {
                        r.Fatal("MSB-NoData", e + p, $"{what} is missing data the game uses without checking (field 0x{p:X}). The game will likely crash.");
                        broken = true;
                    }
                }
                if (broken) continue;

                var type = layout.Small ? f.U8(e + section.TypeAt) : f.I32(e + section.TypeAt);
                if (section.Types > 0 && type >= section.Types)            // Vanilla has -1, which is as unknown to the game, for "other"
                    r.Wrong("MSB-Type", e + section.TypeAt, $"{what} has type {type}, which the game doesn't know. It ignores the entry.");
                else if (section.Types > 0 && type >= 0 && type != last && !types.Add(type))
                    r.Wrong("MSB-TypeOrder", s.At + list + i * w, $"{what} is apart from the other entries of its type ({type}). The game expects them in one row and takes others in their place.");
                last = type;

                if (section.EntityIn != 0 && Var(e + section.EntityIn) is var block and not 0 && f.Has(e + block, section.EntityAt + 4))
                {
                    var id = f.U32(e + block + section.EntityAt);           // 140CF8AD0 and 140CF8DF0 stop at the first
                    if (id is not (0 or uint.MaxValue) && !ids.TryAdd((type, id), title))
                        r.Add("MSB-EntityId", r.Game.MsbSharedIds, e + block + section.EntityAt, $"{what} has the same entity ID ({id}) as {ids[(type, id)]}. The game finds only the first of them by it.");
                }

                void Index(long at, long index, string of, string kind)
                {
                    if (index >= Count(of) || index < -1)                 // 140CF26D0 and the like take it as none. -1 is none in vanilla too
                        r.Wrong("MSB-Reference", at, $"{what} uses {kind} {index}, which isn't in the map. The game acts as if it had none.");
                }
                void Numbers(long at, int count)
                {
                    for (var n = 0; n < count; n++)
                        if (!float.IsFinite(f.F32(at + n * 4)))
                        {
                            r.Wrong("MSB-Number", at + n * 4, $"{what} has a position, rotation or scale that is not a number, so it has no place in the map.");
                            return;
                        }
                }

                if (section.Name == Parts)
                {
                    Index(e + layout.ModelAt, layout.Small ? f.I16(e + layout.ModelAt) : f.I32(e + layout.ModelAt), Models, "model");
                    Numbers(e + layout.Vectors.Part, 9);
                }
                else if (section.Name == Regions)
                {
                    Numbers(e + layout.Vectors.Region, 6);
                    if (!layout.Small && f.I32(e + layout.Shape.Type) is >= 1 and <= 5 && Var(e + layout.Shape.Data) == 0) // 140E87650, 140E13A80
                        r.Fatal("MSB-NoData", e + layout.Shape.Data, $"{what} has a shape, but not its size. The game will likely crash when it uses the region.");
                }
                else if (section.Name == Events && layout.EventIn != 0 && Var(e + layout.EventIn) is var common and not 0 && f.Has(e + common, 8))
                {
                    Index(e + common, f.I32(e + common), Parts, "part");
                    Index(e + common + 4, f.I32(e + common + 4), Regions, "region");
                    if (type == layout.TreasureType && Var(e + layout.TreasureIn) is var treasure and not 0 && f.Has(e + treasure, layout.TreasureAt + 4))
                        Index(e + treasure + layout.TreasureAt, f.I32(e + treasure + layout.TreasureAt), Parts, "part");
                }
            }
        }
    }

    /// <returns>Null when it is not in the file or has no end</returns>
    private static string? Text(GameFile f, long at, bool wide)
    {
        var text = new StringBuilder();
        for (var size = wide ? 2 : 1; f.Has(at, size); at += size)
        {
            var c = wide ? (char)f.U16(at) : (char)f.U8(at);
            if (c == 0) return text.ToString();
            text.Append(!wide && c > 0x7E ? '?' : c);
        }
        return null;
    }
}
