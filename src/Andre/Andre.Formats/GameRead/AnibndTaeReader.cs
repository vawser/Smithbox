#nullable enable

using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// What only shows with the whole ANIBND: which TAEs the game picks up (1401B64A0), and whether the animations that import
/// another one find it (1401B5BB0). The binder itself is left to the container reader.
/// </summary>
public sealed class AnibndTaeReader : IGameFileReader
{
    private const int IdsPerTae = 1_000_000;

    /// <param name="Import">The animation this one imports, or -1</param>
    /// <param name="RunsEvents">Whether the game would run the events (1401B2D50)</param>
    private readonly record struct Anim(int Import, bool RunsEvents, bool HasEvents, long Offset);

    public bool Handles(string name, GameFile file) =>
        name.Contains(".anibnd", StringComparison.OrdinalIgnoreCase) && file.Length >= 0x40 && file.U32(0) == 0x34444E42
        && file.U8(0x31) == 0x74 && file.I64(0x20) == 0x24; // every binder of ER and NR; others are not for this reader

    public void Check(string name, GameFile file, GameReadReport report)
    {
        var count = file.U32(0xC);
        if (!file.Has(0x40, count * 0x24L)) return;

        var taes = new List<(int Id, string Name, long Offset, long Size)>();
        var motions = new HashSet<uint>();
        var newIds = false;
        for (var i = 0L; i < count; i++)
        {
            var entry = 0x40 + i * 0x24;
            var id = file.I32(entry + 0x1C);
            var nameAt = file.U32(entry + 0x20);
            if (!file.Has(nameAt, 2)) continue;
            var path = file.Utf16(nameAt);
            var fileName = path[(path.LastIndexOfAny(['\\', '/']) + 1)..];
            // 140CCF4A0: a marker file changes where the IDs start
            if (id == 9_999_999 && Path.GetFileNameWithoutExtension(fileName) == "ver_0001") newIds = true;
            else if (id >= 1_000_000_000) motions.Add((uint)id - 1_000_000_000);
            else if (fileName.EndsWith(".tae", StringComparison.OrdinalIgnoreCase))
                taes.Add((id, fileName, file.U32(entry + 0x18), file.I64(entry + 0x10)));
        }

        var first = newIds ? 5_000_000 : 3_000_000;                 // 140CCF370
        var anims = new Dictionary<uint, Anim>();
        var strays = new List<(int Slot, uint Id, string Name, Anim Anim)>();
        foreach (var tae in taes)
        {
            var slot = tae.Id - first;
            if (slot is < 0 or >= IdsPerTae)                        // 1401B6553
            {
                report.Wrong("TAE-FileId", -1, $"{tae.Name} has the file ID {tae.Id}. The game only takes files with IDs from {first} to {first + report.Game.TaeSlots - 1} as time acts, so it ignores this one.");
                continue;
            }
            if (slot >= report.Game.TaeSlots)                                   // 1401B6568; the base game has an a999.tae
            {
                report.Notice("TAE-FileId", -1, $"{tae.Name} has the file ID {tae.Id}, and the game only loads time acts up to {first + report.Game.TaeSlots - 1}. It ignores this one.");
                continue;
            }
            if (!file.Has(tae.Offset, tae.Size) || tae.Size < 0x38) continue;
            var inner = new GameFile(file.Data.Slice((int)tae.Offset, (int)tae.Size));
            foreach (var (id, anim) in Animations(inner))
            {
                // 1401B4F45: the TAE is chosen by ID / 1,000,000, and the first one is tried with the whole ID after that
                if (id < IdsPerTae) anims[(uint)(slot * IdsPerTae) + id] = anim with { Offset = tae.Offset + anim.Offset };
                else strays.Add((slot, id, tae.Name, anim with { Offset = tae.Offset + anim.Offset }));
            }
        }
        foreach (var (slot, id, tae, anim) in strays)
            if (slot != 0)
                report.Wrong("TAE-IdRange", anim.Offset, $"Animation {id} in {tae} is over 999,999. The game never finds it: only the first time act can hold larger IDs.");
            else if (!anims.TryAdd(id, anim))
                report.Wrong("TAE-IdRange", anim.Offset, $"Animation {id} in {tae} is ignored: the time act for {id / IdsPerTae} has the same animation, and the game uses that one.");

        foreach (var (id, anim) in anims)
        {
            if (anim.Import < 0) continue;
            var at = (uint)anim.Import;
            var steps = 0;
            Anim target = default;
            var known = true;
            // 1401B51B0 follows at most 30
            while ((known = anims.TryGetValue(at, out target)) && target.Import >= 0 && steps++ < 30) at = (uint)target.Import;
            if (!known && !motions.Contains(at))
                report.Add("TAE-ImportMissing", report.Game.BrokenImports.Contains(id) ? GameReadSeverity.Notice : GameReadSeverity.Wrong,
                    anim.Offset, $"Animation {id} imports animation {at}, which is not in this file. The game gives it no events, and no motion but its own.");
            else if (known && target.Import >= 0)
                report.Wrong("TAE-ImportLoop", anim.Offset, $"Animation {id} imports animations that import each other, or more than 30 in a row. It gets no events.");
            else if (anim.HasEvents)
                report.Notice("TAE-ImportEvents", anim.Offset, $"Animation {id} imports animation {at}, so the game runs that animation's events and ignores its own.");
        }
    }

    /// <summary>The animations the game would find. Stops quietly at bad data: TaeGameReader reports that.</summary>
    private static Dictionary<uint, Anim> Animations(GameFile f)
    {
        var found = new Dictionary<uint, Anim>();
        long block = f.I64(0x20);
        if (f.U32(0x18) == 0 || block <= 0 || !f.Has(block, 0x30)) return found;
        var groups = f.I64(block + 0x10);
        if (groups <= 0 || !f.Has(groups, 0x10)) return found;
        long rangeCount = f.U32(groups), ranges = f.I64(groups + 8), left = f.U32(block + 4);
        if (!f.Has(ranges, rangeCount * 0x10)) return found;
        for (var i = 0L; i < rangeCount; i++)
        {
            uint first = f.U32(ranges + i * 0x10), last = f.U32(ranges + i * 0x10 + 4);
            var start = f.I64(ranges + i * 0x10 + 8);
            var size = (long)last - first + 1;
            if (size <= 0 || (left -= size) < 0 || !f.Has(start, size * 0x10)) continue;
            for (var n = 0L; n < size; n++)
            {
                if (f.U8(start + n * 0x10 + 4) != 0) continue;       // in another time act
                var body = f.I64(start + n * 0x10 + 8);
                if (body <= 0 || !f.Has(body, 0x28)) continue;
                var info = f.I64(body + 0x18);
                var type = info > 0 && f.Has(info, 0x10) ? f.U32(info) : uint.MaxValue;
                var source = type == 1 ? f.I64(info + 8) : 0;
                var import = source > 0 && f.Has(source, 0x10) ? f.I32(source + 8) : -1; // 1401AA2F0
                found.TryAdd((uint)(first + n), new Anim(import, type == 0, f.U16(body + 0x20) > 0 && f.U32(body + 0x24) > 0, start + n * 0x10));
            }
        }
        return found;
    }
}
