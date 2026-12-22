#nullable enable

using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// What only shows with the whole ANIBND: which TAEs the game picks up (1401B64A0), and whether the animations that import
/// another one find it (1401B5BB0). The binder itself is left to the container reader.
/// </summary>
public sealed class AnibndTaeReader : IGameFileReader
{
    /// <summary>How many file IDs belong to time acts, whether or not the game has that many places for them</summary>
    private const int TaeFileIds = 1_000_000;

    /// <param name="Import">The animation this one imports, or -1</param>
    /// <param name="RunsEvents">Whether the game would run the events (1401B2D50)</param>
    private readonly record struct Anim(int Import, bool RunsEvents, bool HasEvents, long Offset);

    public bool Handles(string name, GameFile file) => AnibndFile.Handles(name, file);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (!report.Game.HavokAnimations) return;
        // DSR 140444350: the time act is chosen by ID / 10,000
        var old = report.Game.FirstGeneration;
        var idsPerTae = old ? 10_000 : 1_000_000;
        var files = AnibndFile.Read(file);
        var taes = new List<(int Id, string Name, long Offset, long Size)>();
        var motions = new HashSet<uint>();
        // DSR 140521250: only the last file is looked at, and not its name
        var newIds = old && files.Count > 0 && files[^1].Id == 9_999_999;
        foreach (var f in files)
        {
            var (id, fileName) = (f.Id, f.Name);
            // 140CCF4A0: a marker file changes where the IDs start
            if (!old && id == 9_999_999 && Path.GetFileNameWithoutExtension(fileName) == "ver_0001") newIds = true;
            else if (old && id is >= 0 and < 1_000_000) motions.Add((uint)id);
            else if (id >= 1_000_000_000) motions.Add((uint)id - 1_000_000_000);
            else if (fileName.EndsWith(".tae", StringComparison.OrdinalIgnoreCase))
                taes.Add((id, fileName, f.Data, f.Size));
        }

        var first = newIds ? 5_000_000 : 3_000_000;                 // 140CCF370
        var anims = new Dictionary<uint, Anim>();
        var strays = new List<(int Slot, uint Id, string Name, Anim Anim)>();
        foreach (var tae in taes)
        {
            var slot = tae.Id - first;
            if (slot is < 0 or >= TaeFileIds)                       // 1401B6553, DSR 140521730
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
            foreach (var (id, anim) in old ? OldAnimations(inner) : Animations(inner))
            {
                // 1401B4F45: the TAE is chosen by ID / 1,000,000, and the first one is tried with the whole ID after that
                if (id < idsPerTae) anims[(uint)(slot * idsPerTae) + id] = anim with { Offset = tae.Offset + anim.Offset };
                else strays.Add((slot, id, tae.Name, anim with { Offset = tae.Offset + anim.Offset }));
            }
        }
        foreach (var (slot, id, tae, anim) in strays)
            if (slot != 0)
                report.Wrong("TAE-IdRange", anim.Offset, $"Animation {id} in {tae} is over {idsPerTae - 1:N0}. The game never finds it: only the first time act can hold larger IDs.");
            else if (!anims.TryAdd(id, anim))
                report.Wrong("TAE-IdRange", anim.Offset, $"Animation {id} in {tae} is ignored: the time act for {id / idsPerTae} has the same animation, and the game uses that one.");

        if (old)
        {
            // The player's motions are spread over many archives, and others can name more archives too (1405217E0, 140521680)
            if (name.StartsWith("c0000", StringComparison.OrdinalIgnoreCase) || files.Any(f => f.Id is >= 6_000_000 and < 9_999_999)) return;
            foreach (var (id, anim) in anims)
                if (anim.Import >= 0 && !motions.Contains((uint)anim.Import))
                    report.Wrong("TAE-ImportMissing", anim.Offset, $"Animation {id} plays the motion of animation {anim.Import}, which is not in this file. The game has nothing to play for it.");
            return;
        }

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

    /// <summary>The same for 32-bit offsets. An import only concerns the motion there (DSR 140441178).</summary>
    private static Dictionary<uint, Anim> OldAnimations(GameFile f)
    {
        var found = new Dictionary<uint, Anim>();
        long block = f.U32(0x18);
        if (f.U32(0x14) == 0 || block == 0 || !f.Has(block, 0x20)) return found;
        long groups = f.U32(block + 0xC), left = f.U32(block + 4);
        if (groups == 0 || !f.Has(groups, 8)) return found;
        long rangeCount = f.U32(groups), ranges = f.U32(groups + 4);
        if (!f.Has(ranges, rangeCount * 0xC)) return found;
        for (var i = 0L; i < rangeCount; i++)
        {
            uint first = f.U32(ranges + i * 0xC), last = f.U32(ranges + i * 0xC + 4);
            long start = f.U32(ranges + i * 0xC + 8), size = (long)last - first + 1;
            if (size <= 0 || (left -= size) < 0 || !f.Has(start, size * 8)) continue;
            for (var n = 0L; n < size; n++)
            {
                long body = f.U32(start + n * 8 + 4);
                if (body == 0 || !f.Has(body, 0x1C)) continue;
                long info = f.U32(body + 0x18), source = info > 0 && f.Has(info, 8) && f.U32(info) == 0 ? f.U32(info + 4) : 0;
                var import = source > 0 && f.Has(source, 0xC) && f.U8(source + 5) != 0 ? f.I32(source + 8) : -1;
                found.TryAdd((uint)(first + n), new Anim(import, true, true, start + n * 8));
            }
        }
        return found;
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
