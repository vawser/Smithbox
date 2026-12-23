#nullable enable

using System.Text.RegularExpressions;

namespace Andre.Formats.GameRead;

/// <summary>
/// Cutscenes (MQB) as the games read them. ER 1426E4560 loads the file, 1426BA8F0 finds its parts by walking through all records, 1426E2E90
/// makes the objects of a cut's events. NR 1428600C4, AC6 1411FF6B0, SDT 142689CFD and DS3 1423CE910 do the same.
/// Evidence: Claude/Documentation/File Read Rules (ER)/13. Cutscenes (MQB).md
/// </summary>
public sealed partial class CutsceneGameReader : IGameFileReader
{
    private const int Header = 0x24, NameSize = 0x40, ParameterSize = 0x60, SequenceSize = 0x1C, TimelineSize = 0x14, TransformSize = 0x70;

    /// <summary>The ID of the MQB in the archive of a cutscene. Those below are Havok files, those above are not looked at (ER 140AB76B4)</summary>
    internal const uint BinderId = 100000000;

    private const string NoCheck = "The game doesn't check this and will likely crash.";

    public bool Handles(string name, GameFile f) => name.EndsWith(".mqb", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (r.Game.Cutscenes is not { } own) return;
        if (!Head(f, r, own)) return;

        var resources = f.U32(Header + 0x44);
        var cuts = f.U32(Header + 0x48);
        var at = Header + 0x60L;

        if (Parameters(f, r, ref at, f.U32(Header + 0x4C), "the file") is false) return;

        for (var i = 0u; i < resources; i++)
        {
            if (!Records(f, r, at, 1, 0x50, "resources")) return;
            var label = Name(f, r, at, "resource", i);
            var parameters = f.U32(at + 0x4C);
            at += 0x50;
            if (!Parameters(f, r, ref at, parameters, label)) return;
        }

        for (var i = 0u; i < cuts; i++)
            if (!Cut(f, r, ref at, i, resources)) return;

        Paths(f, r, resources);
    }

    private static bool Head(GameFile f, GameReadReport r, CutsceneRules own)
    {
        bool No(long at, string message)
        {
            r.Fatal("MQB-Format", at, message);
            return false;
        }

        if (!f.Has(0, Header + 0x60)) return No(0, "The file is too short to be a cutscene.");
        if (f.U32(0) != 0x2042514D) return No(0, "This is not a cutscene file (MQB). The game refuses it.");
        if (f.U32(8) is var version && version < 0xC9)                   // ER 1426E46DF
            return No(8, $"The cutscene has version 0x{version:X}, which this game no longer reads. It is from an older game.");
        if (f.U8(4) != 0) return No(4, "The cutscene is marked as big-endian, a console format. The game would turn all its numbers around.");
        if (f.U8(6) != 0) return No(6, "The cutscene is marked as having 64-bit offsets, the format of Dark Souls II. " + NoCheck);   // ER 1426BA96B
        // 3 or more: the names are offsets (ER 1426BBBB0). NR refuses all but 0 (1428600F4)
        if (f.U8(5) is var text && text >= (own.PlainNamesOnly ? 1 : 3) || own.PlainNamesOnly && f.U8(0x21) != 0)
            return No(5, "The header says that names are stored in a way that Smithbox doesn't write, so the game can't read them.");
        if (f.U32(0xC) is var header && header != Header) return No(0xC, $"The contents should start at 0x{Header:X}, but the header says 0x{header:X}. {NoCheck}");
        return f.U32(0x14) == 1 || No(0x14, $"The header has {f.U32(0x14)} where the game wants 1, so it refuses the cutscene.");    // ER 1426E46EC
    }

    private static bool Records(GameFile f, GameReadReport r, long at, long count, int size, string what)
    {
        if (f.Has(at, count * size)) return true;
        r.Fatal("MQB-Data", Math.Clamp(at, 0, f.Length), $"The {what} run past the end of the file. {NoCheck}");
        return false;
    }

    /// <summary>A name has 32 places, the last one for the zero that ends it. The games compare up to that zero.</summary>
    private static string Name(GameFile f, GameReadReport r, long at, string what, long number)
    {
        for (var i = 0; i < NameSize; i += 2)
            if (f.U16(at + i) == 0) return i == 0 ? $"{what} {number}" : f.Utf16(at);

        r.Wrong("MQB-Name", at, $"The name of {what} {number} is longer than 31 characters. The game reads on into the data after it, so it doesn't find the name.");
        return $"{what} {number}";
    }

    /// <summary>Goes through a list of parameters like all code of the games does: only types 10 to 19 have data of their own (ER 1426BA9E0)</summary>
    private static bool Parameters(GameFile f, GameReadReport r, ref long at, uint count, string owner)
    {
        for (var i = 0u; i < count; i++)
        {
            if (!Records(f, r, at, 1, ParameterSize, $"parameters of {owner}")) return false;
            var label = $"{Name(f, r, at, "parameter", i)} of {owner}";
            var type = f.U32(at + 0x40);
            long data = type is >= 10 and <= 19 ? f.I32(at + 0x48) : 0;
            if (data < 0 || !f.Has(at + ParameterSize, data))
            {
                r.Fatal("MQB-Data", at + 0x48, $"The value of {label} takes {data} bytes, which does not fit in the file. {NoCheck}");
                return false;
            }

            if (type == 10 && !Ends(f, at + ParameterSize, data))
                r.Wrong("MQB-Name", at + ParameterSize, $"The text of {label} has no end, so the game reads on into the data after it.");

            Sequences(f, r, at, data, label);
            at += ParameterSize + data;
        }

        return true;
    }

    private static bool Ends(GameFile f, long at, long size)
    {
        for (var end = Math.Min(at + size, f.Length) - 1; at < end; at += 2)
            if (f.U16(at) == 0) return true;
        return false;
    }

    /// <summary>Values that change over time. ER 1426BBCC0 goes through them, 1426E02C0 picks the keys, and 1426DFF90 writes the value into the loaded file.</summary>
    private static void Sequences(GameFile f, GameReadReport r, long parameter, long data, string label)
    {
        long first = f.I32(parameter + 0x50), count = f.U32(parameter + 0x54);
        if (first == 0 || count == 0) return;

        if (!f.Has(first, count * SequenceSize) || f.U32(first) is var size && size != SequenceSize)
        {
            r.Fatal("MQB-Sequence", parameter + 0x50, $"The animation of {label} is not where the file says. {NoCheck}");
            return;
        }

        for (var at = first; at < first + count * SequenceSize; at += SequenceSize)
        {
            long points = f.U32(at + 4), pointSize = f.U32(at + 0x10), pointsAt = f.I32(at + 0x14), target = f.I32(at + 0x18);
            uint type = f.U32(at + 8), curve = f.U8(at + 0xC);

            if (!f.Has(pointsAt, points * pointSize) || points > 0 && pointSize < (curve == 2 ? 0x18 : 0x10))
            {
                r.Fatal("MQB-Sequence", at, $"The keys of the animation of {label} are outside the file, or too small. {NoCheck}");
                continue;
            }

            var bytes = type switch { 1 or 2 or 3 => 1, 4 or 5 => 2, 6 or 7 or 8 => 4, 9 => 8, _ => 0 };
            if (bytes == 0 || curve > 2)
                r.Wrong("MQB-Sequence", at, $"The animation of {label} has value type {type} and curve {curve}. The game can't play that, so the value stays the same.");
            else if (!f.Has(target, bytes))
                r.Fatal("MQB-Sequence", at + 0x18, $"The animation of {label} changes a value outside the file. The game would overwrite other memory, and likely crash.");
            else if (target < parameter + 0x48 || target + bytes > parameter + ParameterSize + data)
                r.Wrong("MQB-Sequence", at + 0x18, $"The animation of {label} changes something else than its own value.");

            for (var i = 1L; i < points; i++)
                if (f.I32(pointsAt + i * pointSize + 8) < f.I32(pointsAt + (i - 1) * pointSize + 8))
                {
                    r.Wrong("MQB-KeyOrder", pointsAt + i * pointSize, $"The keys of the animation of {label} are not in the order of their frames. The game stops at the first later key, so it plays wrong.");
                    break;
                }
        }
    }

    private static bool Cut(GameFile f, GameReadReport r, ref long at, uint number, uint resources)
    {
        if (!Records(f, r, at, 1, ParameterSize, "cuts")) return false;

        var cut = Name(f, r, at, "cut", number);
        uint events = f.U32(at + 0x40), timelines = f.U32(at + 0x50);
        long timelinesAt = f.I32(at + 0x54);
        var parameters = f.U32(at + 0x4C);
        at += ParameterSize;

        if (!Parameters(f, r, ref at, parameters, cut)) return false;

        var parents = new Dictionary<long, int>();
        for (var i = 0u; i < events; i++)
        {
            var start = at;
            if (!Records(f, r, at, 1, 0x30, $"events of {cut}")) return false;

            var label = $"event {i} of {cut}";
            int resource = f.I32(at + 4), timeline = f.I32(at + 8), parent = f.I32(at + 0x28);

            if ((uint)resource >= resources)                             // ER 1426BA0D0 returns null, and 1426E30F2 reads from it
                r.Fatal("MQB-Resource", at + 4, $"{Upper(label)} uses resource {resource}, but the cutscene has {resources}. The game crashes on this.");
            if (timeline < -1 || timeline >= timelines || parent < -1 || parent >= timelines)
                r.Fatal("MQB-Timeline", at + 8, $"{Upper(label)} is on timeline {timeline} under {parent}, but the cut has {timelines}. {NoCheck}");
            if (f.U32(at + 0x20) == 1 && f.I32(at + 0x18) == 0)          // ER 1426C06EA
                r.Wrong("MQB-Loop", at + 0x18, $"{Upper(label)} repeats, but the part to repeat has no length, so the game can't work out the time in it.");

            parents[start] = parent;
            var count = f.U32(at + 0x24);
            at += 0x30;
            if (!Parameters(f, r, ref at, count, label) || !Transforms(f, r, ref at, label)) return false;
        }

        if (!Records(f, r, timelinesAt, timelines, TimelineSize, $"timelines of {cut}")) return false;
        Timelines(f, r, timelinesAt, timelines, cut, parents);
        return true;
    }

    private static string Upper(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    /// <summary>The placement of an event, with a key for each time (ER 1426B9B00, 1426BDCA0)</summary>
    private static bool Transforms(GameFile f, GameReadReport r, ref long at, string label)
    {
        if (!Records(f, r, at, 1, 0x20, $"placement of {label}")) return false;
        if (f.U32(at) is var flags && flags != 0)
        {
            r.Notice("MQB-Placement", at, $"The placement of {label} is of a kind (0x{flags:X}) that the games' own cutscenes don't have. The rest of the file was not checked.");
            return false;
        }

        var keys = f.U32(at + 4);
        long size = 0x20 + (long)keys * TransformSize + f.U32(at + 8) * 0x10L + ((long)f.U32(at + 0xC) + f.U32(at + 0x10)) * 0x28 + f.U32(at + 0x14) * (long)TransformSize;
        if (!f.Has(at, size))
        {
            r.Fatal("MQB-Data", at + 4, $"The placement of {label} has {keys} keys, which run past the end of the file. {NoCheck}");
            return false;
        }

        var last = float.NegativeInfinity;
        for (long i = 0, key = at + 0x20; i < keys; i++, key += TransformSize)
        {
            for (var k = 0; k < TransformSize; k += 4)
                if (!float.IsFinite(f.F32(key + k)))
                {
                    r.Wrong("MQB-Placement", key + k, $"Key {i} of the placement of {label} has a value that is not a number, so nothing it places will show.");
                    break;
                }

            var time = f.F32(key);
            if (time < last)
                r.Wrong("MQB-KeyOrder", key, $"Key {i} of the placement of {label} is at frame {time:0.##}, before the key in front of it. The game stops at the first later key, so it moves wrong.");
            last = time;
        }

        at += size;
        return true;
    }

    private static void Timelines(GameFile f, GameReadReport r, long at, uint count, string cut, Dictionary<long, int> events)
    {
        // To place something, the game climbs from timeline to timeline until it has no parent (ER 1426BC9D0): through its event if there is one
        var parents = new int[count];
        for (var i = 0u; i < count; i++, at += TimelineSize)
        {
            long list = f.I32(at), entries = f.U32(at + 4);
            parents[i] = f.I32(at + 0x10);

            if (parents[i] < -1 || parents[i] >= count)
            {
                r.Fatal("MQB-Timeline", at + 0x10, $"Timeline {i} of {cut} is under timeline {parents[i]}, but the cut has {count}. {NoCheck}");
                parents[i] = -1;
            }

            if (!f.Has(list, entries * 4))
            {
                r.Fatal("MQB-Timeline", at, $"The list of events of timeline {i} of {cut} is outside the file. {NoCheck}");
                continue;
            }

            for (var k = 0L; k < entries; k++)
                if (!events.TryGetValue(f.I32(list + k * 4), out _))
                {
                    r.Fatal("MQB-Timeline", list + k * 4, $"Timeline {i} of {cut} lists an event that is not in the cut. {NoCheck}");
                    break;
                }

            long own = f.I32(at + 8);
            Parameters(f, r, ref own, f.U32(at + 0xC), $"timeline {i} of {cut}");
        }

        var done = new byte[count];                                      // 1: on this climb, 2: known to end
        for (var i = 0; i < count; i++)
        {
            var k = i;
            for (; k >= 0 && done[k] == 0; k = parents[k]) done[k] = 1;
            if (k >= 0 && done[k] == 1)
            {
                r.Fatal("MQB-Timeline", at - (count - k) * TimelineSize + 0x10, $"Timeline {k} of {cut} is under itself, through the timelines above it. The game would never stop looking for the top, and freeze.");
                return;
            }
            for (k = i; k >= 0 && done[k] == 1; k = parents[k]) done[k] = 2;
        }
    }

    private static void Paths(GameFile f, GameReadReport r, uint resources)
    {
        long table = f.I32(0x10);
        if (!f.Has(table, resources * 4L + 2) || !Ends(f, table + resources * 4L, f.Length))
        {
            r.Fatal("MQB-Path", 0x10, $"The list of file paths is outside the file. {NoCheck}");
            return;
        }

        for (var i = 0u; i < resources; i++)
            if (f.I32(table + i * 4) is var path && path != 0 && (path < 0 || !Ends(f, path, f.Length)))
                r.Fatal("MQB-Path", table + i * 4, $"The file path of resource {i} is outside the file. {NoCheck}");
    }

    [GeneratedRegex(@"[\\/](?<scene>[^\\/]+)[\\/]cut(?<cut>\d{1,4})[\\/](?:[^\\/]+[\\/])*a(?<own>\d{1,4})\.hkt$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex HavokPath();

    /// <summary>
    /// The archive of a cutscene. The Havok file of a cut has the name scene#cut0010#a0000 for the game: from its ID in the archive (ER 1426792F0)
    /// on one side, and from the resource's path on the other.
    /// </summary>
    internal static void CheckArchive(string name, GameFile file, List<Binder4.Entry> entries, GameReadReport r)
    {
        static bool Is(Binder4.Entry e, string extension) => e.Name?.EndsWith(extension, StringComparison.OrdinalIgnoreCase) == true;

        foreach (var e in entries)
            if (Is(e, ".mqb") && e.Id != BinderId)
                r.Fatal("BND-FileId", e.Offset, $"{e.Label} has the ID {e.Id}. The game only takes the cutscene from ID {BinderId}, so it can't play.");
            else if (Is(e, ".hkx") && e.Id >= BinderId)
                r.Wrong("BND-FileId", e.Offset, $"{e.Label} has the ID {e.Id}. The game only takes the animations of cuts from IDs below {BinderId}, so it does not use this one.");

        if (entries.FindIndex(e => e.Id == BinderId && Is(e, ".mqb")) is var at && at < 0 || !file.Has(entries[at].Data, entries[at].Size)) return;

        var scene = name[(name.LastIndexOfAny(['\\', '/']) + 1)..].Split('.')[0];
        var ids = entries.Where(e => e.Id < BinderId).Select(e => e.Id!.Value).ToHashSet();
        foreach (var path in PathsOf(new GameFile(file.Data.Slice((int)entries[at].Data, (int)entries[at].Size))))
            if (HavokPath().Match(path) is { Success: true } m && m.Groups["scene"].Value.Equals(scene, StringComparison.OrdinalIgnoreCase)
                && uint.Parse(m.Groups["cut"].Value) * 10000 + uint.Parse(m.Groups["own"].Value) is var id && !ids.Contains(id))
                r.Wrong("MQB-Havok", entries[at].Offset, $"The cutscene uses {path[(path.LastIndexOfAny(['\\', '/']) + 1)..]} of cut{m.Groups["cut"].Value}, but the archive has no file with the ID {id}. What it animates will not move.");
    }

    /// <summary>The file paths of the resources, as far as they can be read. What is wrong with them is said by the check of the file itself.</summary>
    private static IEnumerable<string> PathsOf(GameFile f)
    {
        if (!f.Has(0, Header + 0x60)) yield break;
        long table = f.I32(0x10), count = f.U32(Header + 0x44);
        if (!f.Has(table, count * 4)) yield break;
        for (var i = 0L; i < count; i++)
            if (f.I32(table + i * 4) is var path and > 0 && Ends(f, path, f.Length))
                yield return f.Utf16(path);
    }
}

/// <param name="PlainNamesOnly">The game refuses files whose header says that names are stored in another way (NR 1428600F4)</param>
public sealed record CutsceneRules(bool PlainNamesOnly = false);
