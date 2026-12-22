#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// An event file. 140CE3D10 copies it into a block with room for an index of the events (140CE37A0), and events, instructions and
/// arguments are then read from the copy by offset. Neither the magic, the version nor any offset is checked.
/// Dark Souls Remastered (1407D5EF0) does the same with 32-bit offsets.
/// </summary>
public sealed class EmevdGameReader : IGameFileReader
{
    private const uint Evd = 0x00445645;

    public bool Handles(string name, GameFile file) =>
        file.Length >= 4 && file.U32(0) == Evd || name.EndsWith(".emevd", StringComparison.OrdinalIgnoreCase);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (!r.Game.ReadsEmevd) return;

        var wide = r.Game.WideFiles;
        long w = wide ? 8 : 4, eventSize = wide ? 0x30 : 0x1C, instructionSize = wide ? 0x20 : 0x18, parameterSize = wide ? 0x20 : 0x14;
        if (!f.Has(0, 0x10 + 16 * w) || f.U32(0) != Evd)
        {
            r.Fatal("EMEVD-Format", 0, "This is not an event file. The game reads it as one anyway, and will likely crash.");
            return;
        }
        if (f.U8(4) != 0 || f.U8(5) != (wide ? 0xFF : 0))
        {
            r.Fatal("EMEVD-Format", 4, $"The event file is in the format of another game. {r.Game.Name} doesn't check this and will likely crash.");
            return;
        }

        // The index goes where the file says it ends, in a block measured by where it does end
        long Up(long x) => x + 15 & ~15L;
        if (Up(f.U32(0xC)) != Up(f.Length))
            r.Fatal("EMEVD-Size", 0xC, $"The file says it is 0x{f.U32(0xC):X} bytes long, but it is 0x{f.Length:X}. The game writes its list of events over the file or past its end.");

        long Var(long at) => wide ? f.I64(at) : f.U32(at);
        long Head(int i) => Var(0x10 + i * w);
        long count = f.U32(0x10), events = Head(1), instructions = Head(3), parameters = Head(9), arguments = Head(13), strings = Head(15);
        long links = f.U32(0x10 + 10 * w), linkTable = Head(11);
        if (!f.Has(events, count * eventSize))
        {
            r.Fatal("EMEVD-Events", 0x10, $"The file says it has {count} events, but they do not fit in it.");
            return;
        }

        for (var i = 0L; i < links; i++)                                  // 140CE39D0 reads 32 bits of the offset
            if (!f.Has(linkTable + i * w, w) || !Ends(f, strings + f.U32(linkTable + i * w)))
            {
                r.Fatal("EMEVD-Link", linkTable + i * w, $"The name of linked file {i} is outside the file. The game reads it when it loads the events.");
                break;
            }

        var seen = new HashSet<uint>();
        for (var i = 0L; i < count; i++)
        {
            var e = events + i * eventSize;
            var id = f.U32(e);                                           // Only 32 bits are compared (140CE36E0)
            if (!seen.Add(id))
                r.Wrong("EMEVD-Duplicate", e, $"Event {id} is in the file more than once. Only one of them runs.");

            long lines = f.U32(e + w), start = Var(e + 2 * w), swaps = f.U32(e + 3 * w), swapStart = Var(e + 4 * w);
            if (lines > 0 && (start < 0 || !f.Has(instructions + start, lines * instructionSize)))
            {
                r.Fatal("EMEVD-Instructions", e, $"The instructions of event {id} are outside the file.");
                continue;
            }
            for (var l = 0L; l < lines; l++)
            {
                var at = instructions + start + l * instructionSize;
                long length = f.U32(at + 8), args = wide ? f.I64(at + 0x10) : f.U32(at + 0xC);
                if (length > 0 && (args < 0 || !f.Has(arguments + args, length)))
                    r.Fatal("EMEVD-Arguments", at, $"The arguments of instruction {l} in event {id} are outside the file.");
            }

            if (swaps > 0 && (swapStart < 0 || !f.Has(parameters + swapStart, swaps * parameterSize)))
            {
                r.Fatal("EMEVD-Parameters", e, $"The parameters of event {id} are outside the file.");
                continue;
            }
            for (var s = 0L; s < swaps; s++)                             // 1405861F0 copies them over the arguments, without a check
            {
                var at = parameters + swapStart + s * parameterSize;
                long line = f.U32(at), target = Var(at + w), bytes = f.U32(at + 3 * w);
                if (line >= lines)
                {
                    r.Wrong("EMEVD-ParameterLine", at, $"A parameter of event {id} is for instruction {line}, which the event doesn't have. The game ignores it.");
                    continue;
                }
                var length = (long)f.U32(instructions + start + line * instructionSize + 8);
                if (length == 0)
                    r.Wrong("EMEVD-ParameterLine", at, $"A parameter of event {id} is for instruction {line}, which has no arguments. The game ignores it.");
                else if (target < 0 || target + bytes > Up(length))
                    r.Fatal("EMEVD-ParameterRange", at, $"A parameter of event {id} is written past the end of the arguments of instruction {line}. The game overwrites other memory, and can crash.");
                else if (target + bytes > length)
                    r.Wrong("EMEVD-ParameterRange", at, $"A parameter of event {id} is written past the end of the arguments of instruction {line}, where nothing reads it.");
            }
        }
    }

    private static bool Ends(GameFile f, long at)
    {
        for (; f.Has(at, 2); at += 2)
            if (f.U16(at) == 0) return true;
        return false;
    }
}
