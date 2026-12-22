#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Time acts with 32-bit offsets, as Dark Souls Remastered reads them (140443DA0): it copies as many bytes as the header says, then turns
/// each stored offset into a pointer in place. Nothing is validated on the way but two header bytes, where it stops with an error.
/// Unlike later games it runs the events straight from the animation's own list, and an import only concerns the motion.
/// Rules and evidence: Claude/Documentation/File Read Rules (DS1R).md
/// </summary>
internal sealed class TaeFirstPass(GameFile file, GameReadReport report)
{
    /// <summary>Fields the game has already turned into a pointer. It keeps no record of this, so a second time breaks them.</summary>
    private readonly HashSet<long> bound = [];

    /// <summary>A stored offset the game adds the file's address to. Returns 0 (left out) when it is 0 or unusable.</summary>
    /// <param name="needed">Bytes the game reads at the target; 0 when it only makes the pointer</param>
    private long Bind(long field, long needed, string what)
    {
        if (!file.Has(field, 4))
        {
            report.Fatal("TAE-Pointer", field, $"The offset of {what} is itself outside the file. The game will likely crash when it loads it.");
            return 0;
        }
        long target = file.U32(field);
        if (target == 0) return 0;
        if (!bound.Add(field))
        {
            report.Fatal("TAE-Shared", field, $"The data holding the offset of {what} is used in two places. The game converts it once for each use, which breaks it: it will likely crash when it loads this file.");
            return 0;
        }
        if (needed > 0 && !file.Has(target, needed))
        {
            report.Fatal("TAE-Pointer", field, $"The offset of {what} (0x{target:X}) is outside the file (0x{file.Length:X} bytes). The game will likely crash.");
            return 0;
        }
        return target;
    }

    /// <summary>The offset is 0, as opposed to one Bind has already reported</summary>
    private bool Missing(long field) => file.Has(field, 4) && file.U32(field) == 0;

    /// <summary>A counted list: its start, or 0 when there is none or it can't be read</summary>
    private long List(long field, long count, long size, string what)
    {
        var start = Bind(field, 0, what);
        if (count == 0) return 0;
        if (Missing(field))
            report.Fatal("TAE-Count", field, $"The file says it has {count} of {what}, but not where they are. The game will likely crash.");
        else if (start != 0 && !file.Has(start, count * size))
            report.Fatal("TAE-Count", field, $"The file says it has {count} of {what}, but they don't fit in it. The game reads past the end and will likely crash.");
        else return start;
        return 0;
    }

    public void Run()
    {
        if (file.Length == 0)
        {
            report.Notice("TAE-Empty", 0, "The file is empty, so the game passes over it.");
            return;
        }
        if (!file.Has(0, 0x40))
        {
            report.Fatal("TAE-Header", 0, "The file is too short to hold its header. The game will read past its end.");
            return;
        }
        // Not compared by the game, but newer versions have 64-bit offsets
        if (file.U32(8) != report.Game.TaeVersion)
            report.Notice("TAE-Version", 8, $"The format version is 0x{file.U32(8):X}, not {report.Game.Name}'s 0x{report.Game.TaeVersion:X}. The game doesn't check it, and reads the file as if it were its own version.");
        if (file.U8(0x20) < 2 || file.U8(0x22) < 1)                     // 140443899, 1404438B2
        {
            report.Fatal("TAE-Header", 0x20, $"Header values 0x20 and 0x22 are {file.U8(0x20)} and {file.U8(0x22)}. The game needs at least 2 and 1, and stops with an error otherwise.");
            return;
        }
        long size = file.U32(0xC);
        if (size < file.Length)
            report.Fatal("TAE-Size", 0xC, $"The header says the file is 0x{size:X} bytes long, but it has 0x{file.Length:X}. The game only copies what the header says, so the end is missing and it will likely crash.");
        else if (size > file.Length)
            report.Notice("TAE-Size", 0xC, $"The header says the file is 0x{size:X} bytes long, but it has 0x{file.Length:X}. The game copies unrelated memory after its end.");

        var blockCount = file.U32(0x14);
        var block = List(0x18, blockCount, 0x20, "animation lists");
        if (blockCount == 0)
            report.Wrong("TAE-Header", 0x14, "The file says it has no animation list, so the game finds no animation in it.");
        if (block != 0)
        {
            if (blockCount > 1)
                report.Wrong("TAE-Header", 0x14, $"The file has {blockCount} animation lists, and the game only uses the first.");
            for (var i = 0L; i < blockCount; i++) Block(block + i * 0x20, i == 0);
        }

        var parts = Bind(0x1C, 8, "the list of animation lists");
        var partList = parts == 0 ? 0 : List(parts + 4, file.U32(parts), 0x10, "entries in the list of animation lists");
        if (partList != 0)
            for (var i = 0L; i < file.U32(parts); i++) Bind(partList + i * 0x10 + 8, 0, "an animation list");
    }

    private void Block(long block, bool used)
    {
        long count = file.U32(block + 4);
        var entries = List(block + 8, count, 8, "animations");
        if (entries == 0) count = 0;
        for (var i = 0L; i < count; i++)
        {
            var entry = entries + i * 8;
            var id = file.U32(entry);
            var body = Bind(entry + 4, 0x1C, $"animation {id}'s data");
            if (body != 0) Body(id, body);
            else if (used && Missing(entry + 4))
                report.Wrong("TAE-NoData", entry + 4, $"Animation {id} has no data. The game treats it as if it were not in the file.");
        }

        var groups = Bind(block + 0xC, 8, "the animation ID ranges");
        long rangeCount = groups == 0 ? 0 : file.U32(groups);
        var ranges = groups == 0 ? 0 : List(groups + 4, rangeCount, 0xC, "animation ID ranges");
        if (rangeCount == 0 || ranges != 0)
        {
            for (var i = 0L; i < rangeCount; i++) Bind(ranges + i * 0xC + 8, 0, "an animation ID range's first animation");
            if (used) Lookup(entries, count, ranges, rangeCount);
        }

        var names = Bind(block + 0x10, 8, "the skeleton and SIB names");
        if (names != 0) Bind(names + 4, 0, "the skeleton and SIB names");
    }

    /// <summary>140444220: the first range holding the ID, then its first animation plus (ID - first ID) entries</summary>
    private void Lookup(long entries, long count, long ranges, long rangeCount)
    {
        var found = new Dictionary<uint, long>();
        var steps = 0L;
        for (var i = 0L; i < rangeCount; i++)
        {
            var range = ranges + i * 0xC;
            uint first = file.U32(range), last = file.U32(range + 4);
            long start = file.U32(range + 8);
            if (first > last)
            {
                report.Wrong("TAE-Range", range, $"The animation ID range {first} to {last} is backwards, so the game finds nothing in it.");
                continue;
            }
            var size = (long)last - first + 1;
            if (start < entries || (start - entries) % 8 != 0 || (start - entries) / 8 + size > count)
            {
                report.Fatal("TAE-Range", range, $"The animation ID range {first} to {last} covers more than the animations in the file. The game will read unrelated data as an animation and likely crash.");
                continue;
            }
            // Overlapping ranges could make this quadratic; no valid file gets here
            if ((steps += size) > 4L * count + 16) break;
            for (var n = 0L; n < size; n++) found.TryAdd((uint)(first + n), start + n * 8);
        }
        for (var i = 0L; i < count; i++)
        {
            var entry = entries + i * 8;
            var id = file.U32(entry);
            if (!found.TryGetValue(id, out var at))
                report.Wrong("TAE-NotFound", entry, $"Animation {id} is not in any of the file's ID ranges, so the game never finds it: none of its events run.");
            else if (at != entry && file.U32(at) == id)
                report.Wrong("TAE-Duplicate", entry, $"Animation {id} is in the file twice. The game only uses the first.");
            else if (at != entry)
                report.Wrong("TAE-NotFound", entry, $"Looking up animation {id} gives animation {file.U32(at)} instead, so the game plays the wrong events.");
        }
    }

    private void Body(uint id, long body)
    {
        // The game keeps values of its own in the upper half of both counts
        var eventCount = file.U32(body);
        if (eventCount > ushort.MaxValue)
            report.Fatal("TAE-EventCount", body, $"Animation {id} has {eventCount} events, and the game can only read 65,535. It will likely crash when it reaches the others.");
        var usable = (ushort)eventCount;
        var events = new HashSet<long>();
        var list = List(body + 4, usable, 0xC, $"events in animation {id}");
        for (var i = 0L; list != 0 && i < usable; i++)
        {
            events.Add(list + i * 0xC);
            Event(id, list + i * 0xC);
        }

        long groupCount = file.U32(body + 8);
        var groups = List(body + 0xC, groupCount, 0xC, $"event groups in animation {id}");
        for (var i = 0L; groups != 0 && i < groupCount; i++)
        {
            var group = groups + i * 0xC;
            long inGroup = file.U16(group);
            var indices = List(group + 4, inGroup, 4, $"events in an event group of animation {id}");
            for (var n = 0L; indices != 0 && n < inGroup; n++)
            {
                var ev = file.U32(indices + n * 4);
                // Only cutscenes have groups, and are played through them (140445F70)
                if (!events.Contains(ev))
                    report.Fatal("TAE-EventIndex", indices + n * 4, $"An event group in animation {id} points at something that is not an event (0x{ev:X}). The game will likely crash when it plays the cutscene.");
            }
            var data = Bind(group + 8, 8, $"an event group's data in animation {id}");
            if (data != 0) Bind(data + 4, 0, $"an event group's data in animation {id}");
        }

        Bind(body + 0x14, 0, $"animation {id}'s times");                 // the table itself is not read

        var info = Bind(body + 0x18, 8, $"animation {id}'s source info");
        if (info == 0) return;
        var source = Bind(info + 4, 0xC, $"animation {id}'s source info");
        if (source == 0 && file.U32(info) == 0 && Missing(info + 4))    // 140441178
            report.Fatal("TAE-NoSource", info + 4, $"Animation {id} has a source type but no source info. The game reads it anyway and crashes.");
    }

    private void Event(uint id, long ev)
    {
        // A time without an offset stays 0
        var startAt = Bind(ev, 4, $"an event's start time in animation {id}");
        var endAt = Bind(ev + 4, 4, $"an event's end time in animation {id}");
        float start = startAt == 0 ? 0 : file.F32(startAt), end = endAt == 0 ? 0 : file.F32(endAt);
        var data = Bind(ev + 8, 8, $"an event's data in animation {id}");
        if (data == 0)
        {
            if (Missing(ev + 8))
                report.Wrong("TAE-NoEventData", ev, $"An event at {start:0.###}s in animation {id} has no type or parameters. The game ignores it.");
            return;
        }
        var type = file.U32(data);
        // 1404446B0: runs while start <= now and end > the time of the last frame
        if (float.IsNaN(start) || float.IsNaN(end))
            report.Wrong("TAE-Time", ev, $"Event {type} in animation {id} has a time that is not a number. The game never runs it.");
        else if (end < start)
            report.Notice("TAE-Time", ev, $"Event {type} in animation {id} ends ({end:0.###}s) before it starts ({start:0.###}s). The game only runs it if a frame happens to cover both times.");
        if (Bind(data + 4, 1, $"event {type}'s parameters in animation {id}") == 0 && Missing(data + 4))
            // Event 16 (blending) has none in 22 of the game's own time acts, and is looked at with care (140434F70)
            report.Add("TAE-NoParameters", type == 16 ? GameReadSeverity.Notice : GameReadSeverity.Wrong, data + 4, $"Event {type} in animation {id} has no parameters. The game ignores the event.");
    }
}
