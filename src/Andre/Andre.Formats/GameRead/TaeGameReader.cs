#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Reads a TAE (time act) the way eldenring.exe does. The game binds the file in place (142652D40 -> 142652810): it turns
/// each stored offset into a pointer, and each event's time offsets into the times. Nothing is validated on the way.
/// Nightreign's loader (NR 1427D0940) does the same, with the additions of <see cref="GameReadProfile.TaeLinks"/>.
/// Rules and evidence: Claude/Documentation/File Read Rules (ER)/2. Time acts (TAE).md and File Read Rules (NR).md
/// </summary>
public sealed class TaeGameReader : IGameFileReader
{
    private const long AnimEntrySize = 0x10;
    private const long EventSize = 0x18;
    private const long EventGroupSize = 0x20;

    public bool Handles(string name, GameFile file) =>
        file.Length >= 4 ? file.U32(0) == 0x20454154 : name.EndsWith(".tae", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (!report.Game.HavokAnimations) return;
        if (report.Game.FirstGeneration) new TaeFirstPass(file, report).Run();
        else new Pass(file, report).Run();
    }

    private sealed class Pass(GameFile file, GameReadReport report)
    {
        /// <summary>Fields the game has already turned into a pointer. It keeps no record of this, so a second time breaks them.</summary>
        private readonly HashSet<long> bound = [];
        private readonly HashSet<long> events = [];
        private readonly HashSet<long> grouped = [];
        private readonly List<(uint Id, long Offset, int EventCount)> groupQueue = [];
        private readonly HashSet<long> bodies = [];
        private readonly bool links = report.Game.TaeLinks, wide = report.Game.TaeWideGroups;

        /// <summary>Whether event groups hold 64-bit offsets</summary>
        private bool wideLists;

        /// <summary>
        /// A stored offset the game adds the file's address to. Returns 0 (left out) when it is 0 or unusable.
        /// </summary>
        /// <param name="needed">Bytes the game reads at the target; 0 when it only makes the pointer</param>
        private long Bind(long field, long needed, string what)
        {
            if (!file.Has(field, 8))
            {
                report.Fatal("TAE-Pointer", field, $"The offset of {what} is itself outside the file. The game will likely crash when it loads it.");
                return 0;
            }
            var target = file.I64(field);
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
        private bool Missing(long field) => file.Has(field, 8) && file.I64(field) == 0;

        private bool Array(long start, long count, long size, string what)
        {
            if (count <= file.Length / size && file.Has(start, count * size)) return true;
            report.Fatal("TAE-Count", start, $"The file says it has {count} {what}, but they don't fit in it. The game reads past the end and will likely crash.");
            return false;
        }

        public void Run()
        {
            if (file.Length == 0)
            {
                // 1401B64A0, AC6 1403BF660: a file of no size is passed over
                report.Notice("TAE-Empty", 0, "The file is empty, so the game passes over it.");
                return;
            }
            if (!file.Has(0, 0x38))
            {
                report.Fatal("TAE-Header", 0, "The file is too short to hold its header. The game will read past its end.");
                return;
            }
            // Never compared by the game (142652810 starts at +10), but every file of both games has it, and other versions differ in layout
            if (file.U32(8) != report.Game.TaeVersion)
                report.Notice("TAE-Version", 8, $"The format version is 0x{file.U32(8):X}, not {report.Game.Name}'s 0x{report.Game.TaeVersion:X}. The game doesn't check it, and reads the file as if it were its own version.");

            var fileInfo = Bind(0x10, wide ? 0xA : 0, "the file info");    // 142652832
            wideLists = wide && fileInfo != 0 && file.U8(fileInfo + 9) != 0;   // NR 1427D0D00
            var blockCount = file.U32(0x18);                        // 14265285B
            var block = Bind(0x20, 0x30, "the animation list");     // 142652843

            if (blockCount == 0)
                report.Wrong("TAE-Header", 0x18, "The file says it has no animation list, so the game ignores every animation in it."); // 142652769
            else if (Missing(0x20))
                report.Fatal("TAE-Header", 0x20, "The file has no animation list where it says there is one. The game will likely crash when it looks up an animation."); // 14265276F
            else if (block != 0 && Array(block, blockCount, 0x30, "animation lists"))
            {
                if (blockCount > 1)
                    report.Wrong("TAE-Header", 0x18, $"The file has {blockCount} animation lists, and the game only uses the first."); // 14265276F, 1426527CF
                for (var i = 0L; i < blockCount; i++) Block(block + i * 0x30, i == 0);
                foreach (var g in groupQueue) EventGroups(g.Id, g.Offset, g.EventCount);
            }

            // 142652C97: bound, but no reader was found
            var parts = Bind(0x28, 0x10, "the list of animation lists");
            var partList = parts == 0 ? 0 : Bind(parts + 8, 0, "the list of animation lists");
            if (partList != 0 && Array(partList, file.U32(parts), 0x10, "entries in the list of animation lists"))
                for (var i = 0L; i < file.U32(parts); i++) Bind(partList + i * 0x10 + 8, 0, "an animation list");
        }

        private void Block(long block, bool used)
        {
            var count = file.U32(block + 4);
            var entries = Bind(block + 8, 0, "the animations");     // 1426528AB
            if (count > 0 && Missing(block + 8))
                report.Fatal("TAE-Count", block + 8, $"The file says it has {count} animations but not where they are. The game will likely crash."); // 1426527C0
            else if (count > 0 && entries != 0 && Array(entries, count, AnimEntrySize, "animations"))
            {
                for (var i = 0L; i < count; i++)                    // 1426528E0
                {
                    var entry = entries + i * AnimEntrySize;
                    var id = file.U32(entry);
                    if (links && file.U8(entry + 4) != 0)           // NR 1427D0A30: the ID of a time act and of an animation in it
                    {
                        report.Notice("TAE-Link", entry + 4, $"Animation {id} points at an animation in another time act, which none of {report.Game.Name}'s own files do. It was not checked.");
                        continue;
                    }
                    var body = Bind(entry + 8, links ? 0x2D : 0x28, $"animation {id}'s data");
                    if (links && body != 0)
                    {
                        // NR 1427D0A64: the game marks the data it has converted, and skips what is marked
                        if (!bodies.Add(body)) continue;
                        if (file.U8(body + 0x2C) != 0)
                        {
                            report.Fatal("TAE-Marked", body + 0x2C, $"Animation {id} is marked as already loaded (byte 0x2C is {file.U8(body + 0x2C)}). The game then leaves its offsets as they are, and will likely crash when it uses them.");
                            continue;
                        }
                    }
                    if (body != 0) Body(id, body);
                    else if (used && file.I64(entry + 8) == 0)
                        report.Wrong("TAE-NoData", entry + 8, $"Animation {id} has no data. The game treats it as if it were not in the file."); // 1426527B2
                }
            }
            else count = 0;

            var groups = Bind(block + 0x10, 0x10, "the animation ID ranges");   // 142652BF2
            var ranges = groups == 0 ? 0 : Bind(groups + 8, 0, "the animation ID ranges");
            var rangeCount = groups == 0 ? 0 : file.U32(groups);
            if (rangeCount > 0 && Missing(groups + 8))
                report.Fatal("TAE-Count", groups + 8, $"The file says it has {rangeCount} animation ID ranges but not where they are. The game will likely crash."); // 142652790
            else if (rangeCount == 0 || ranges != 0 && Array(ranges, rangeCount, 0x10, "animation ID ranges"))
            {
                for (var i = 0L; i < rangeCount; i++) Bind(ranges + i * 0x10 + 8, 0, "an animation ID range's first animation");
                if (used) Lookup(entries, count, ranges, rangeCount);
            }

            var names = Bind(block + 0x18, 0x10, "the skeleton and SIB names"); // 142652C3C
            if (names != 0) Bind(names + 8, 0, "the skeleton and SIB names");
        }

        /// <summary>
        /// 142652760: the animations are found only through the ID ranges: the first range holding the ID, then its first
        /// animation plus (ID - first ID) entries. The ID stored with the animation is never compared.
        /// </summary>
        private void Lookup(long entries, uint count, long ranges, uint rangeCount)
        {
            var found = new Dictionary<uint, long>();
            var steps = 0L;
            for (var i = 0L; i < rangeCount; i++)
            {
                var range = ranges + i * 0x10;
                uint first = file.U32(range), last = file.U32(range + 4);
                var start = file.I64(range + 8);
                if (first > last)
                {
                    report.Wrong("TAE-Range", range, $"The animation ID range {first} to {last} is backwards, so the game finds nothing in it.");
                    continue;
                }
                var size = (long)last - first + 1;
                if (start < entries || (start - entries) % AnimEntrySize != 0 || (start - entries) / AnimEntrySize + size > count)
                {
                    report.Fatal("TAE-Range", range, $"The animation ID range {first} to {last} covers more than the animations in the file. The game will read unrelated data as an animation and likely crash.");
                    continue;
                }
                // Overlapping ranges could make this quadratic; no valid file gets here
                if ((steps += size) > 4L * count + 16) break;
                for (var n = 0L; n < size; n++) found.TryAdd((uint)(first + n), start + n * AnimEntrySize);
            }
            for (var i = 0L; i < count; i++)
            {
                var entry = entries + i * AnimEntrySize;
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
            // 142652906: the game writes the header's version byte over +22, so only 16 bits of the event count are used
            var eventCount = file.U32(body + 0x20);
            if (eventCount > ushort.MaxValue)
                report.Fatal("TAE-EventCount", body + 0x20, $"Animation {id} has {eventCount} events, and the game can only read 65,535. It will likely crash when it reaches the others.");

            var list = Bind(body, 0, $"animation {id}'s events");
            var usable = (ushort)eventCount;
            if (usable > 0 && Missing(body))
                report.Fatal("TAE-Count", body, $"Animation {id} says it has {eventCount} events, but not where they are. The game will likely crash.");
            else if (usable > 0 && list != 0 && Array(list, usable, EventSize, $"events in animation {id}"))
                for (var i = 0L; i < usable; i++) Event(id, list + i * EventSize);
            else usable = 0;

            Bind(body + 0x10, 0, $"animation {id}'s times");         // 142652BA6: the table itself is not read
            AnimFile(id, body, usable);

            var groupCount = file.U32(body + 0x24);
            var groups = Bind(body + 8, 0, $"animation {id}'s event groups");   // 142652B39
            if (groupCount > 0 && Missing(body + 8))
                report.Fatal("TAE-Count", body + 8, $"Animation {id} says it has {groupCount} event groups, but not where they are. The game will likely crash."); // 142652410
            else if (groupCount > 0 && wide && Missing(0x10))
                report.Fatal("TAE-Header", 0x10, "The file has event groups but no file info. The game will crash when it loads it."); // NR 1427D0D00
            else if (groupCount > 0 && groups != 0 && Array(groups, groupCount, EventGroupSize, $"event groups in animation {id}"))
                for (var i = 0L; i < groupCount; i++)
                {
                    var group = groups + i * EventGroupSize;
                    // Checked once every animation's events have been read
                    groupQueue.Add((id, group, usable));
                    Bind(group + 8, 0, $"a list of events in animation {id}");
                    var data = Bind(group + 0x10, 0x10, $"an event group's data in animation {id}");
                    if (data != 0) Bind(data + 8, 0, $"an event group's data in animation {id}");
                }
            // Groups come after every event below, so what is left of this animation's events is looked for there
            if (usable > 0) groupQueue.Add((id, -list, usable));
        }

        private void AnimFile(uint id, long body, int eventCount)
        {
            var info = Bind(body + 0x18, 0x10, $"animation {id}'s source info");    // 142652BB6
            if (info == 0)
            {
                // 1401B2D8B
                if (eventCount > 0 && file.I64(body + 0x18) == 0)
                    report.Wrong("TAE-SourceType", body + 0x18, $"Animation {id} has no source info. The game never runs the events of such an animation.");
                return;
            }
            var type = file.U32(info);
            var source = Bind(info + 8, 0x10, $"animation {id}'s source info");     // read to +10: 1401AA320, 1401AA210
            if (type > 1)
                report.Wrong("TAE-SourceType", info, $"Animation {id} has the unknown source type {type}. The game never runs its events."); // 1401B2D98
            else if (type == 1 && file.I64(info + 8) == 0 || type == 1 && source != 0 && file.I32(source + 8) < 0)
                report.Wrong("TAE-NoSource", info, $"Animation {id} is set to import another animation, but not which one. It gets no events."); // 1401AA2F0
        }

        private void Event(uint id, long ev)
        {
            events.Add(ev);
            // 142652944: a time without an offset stays 0
            var startAt = Bind(ev, 4, $"an event's start time in animation {id}");
            var endAt = Bind(ev + 8, 4, $"an event's end time in animation {id}");
            float start = startAt == 0 ? 0 : file.F32(startAt), end = endAt == 0 ? 0 : file.F32(endAt);
            var data = Bind(ev + 0x10, 0x10, $"an event's data in animation {id}");
            if (data == 0)
            {
                // 1426524E3: type -1
                if (file.I64(ev + 0x10) == 0)
                    report.Wrong("TAE-NoEventData", ev, $"An event at {start:0.###}s in animation {id} has no type or parameters. The game ignores it.");
                return;
            }
            var type = file.U32(data);
            // 14265246C: runs while start <= now and end > the time of the last frame
            if (float.IsNaN(start) || float.IsNaN(end))
                report.Wrong("TAE-Time", ev, $"Event {type} in animation {id} has a time that is not a number. The game never runs it.");
            else if (end < start)
                report.Notice("TAE-Time", ev, $"Event {type} in animation {id} ends ({end:0.###}s) before it starts ({start:0.###}s). The game only runs it if a frame happens to cover both times.");

            var parameters = Bind(data + 8, 1, $"event {type}'s parameters in animation {id}");
            if (parameters != 0 || file.I64(data + 8) != 0) return;
            if (report.Game.TaeEarlyEvents.Contains(type)) // 1401AA41B reads them without a check, while the animations are loaded
                report.Fatal("TAE-NoParameters", data + 8, $"Event {type} in animation {id} has no parameters. The game will crash when it loads the animations.");
            else            // 14042E792, 14042F740
                report.Wrong("TAE-NoParameters", data + 8, $"Event {type} in animation {id} has no parameters. The game ignores the event.");
        }

        private void EventGroups(uint id, long group, int eventCount)
        {
            if (group < 0)
            {
                for (var i = 0L; i < eventCount; i++)
                    if (!grouped.Contains(-group + i * EventSize))
                        report.Wrong("TAE-NoEventGroup", -group + i * EventSize, $"An event in animation {id} is in no event group, so the game never runs it."); // 1426523D0
                return;
            }
            var stored = file.I64(group);
            if (stored is < 0 or > ushort.MaxValue) // 14265241F, and 142652B60 writes over the byte at +2
                report.Wrong("TAE-EventCount", group, $"An event group in animation {id} has {stored} events, and the game can only read 65,535. The others never run.");
            var count = file.U16(group);
            var list = file.I64(group + 8);
            if (count == 0) return;
            if (list == 0)
            {
                report.Fatal("TAE-Count", group + 8, $"An event group in animation {id} says it has {count} events, but not where they are. The game will likely crash."); // 142652440
                return;
            }
            var size = wideLists ? 8 : 4;
            if (!Array(list, count, size, $"events in an event group of animation {id}")) return;
            for (var i = 0; i < count; i++)
            {
                var ev = wideLists ? file.I64(list + i * 8) : file.U32(list + i * 4);
                if (!events.Contains(ev))   // 142652443: used as an offset from the file's start
                    report.Fatal("TAE-EventIndex", list + i * size, $"An event group in animation {id} points at something that is not an event (0x{ev:X}). The game will likely crash when it plays the animation.");
                else if (!grouped.Add(ev))
                    report.Notice("TAE-EventTwice", list + i * size, $"An event in animation {id} is listed by event groups more than once. The game runs it once for each.");
            }
        }
    }
}
