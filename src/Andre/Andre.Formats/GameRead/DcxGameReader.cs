#nullable enable

using System.Buffers.Binary;
using System.Text;

namespace Andre.Formats.GameRead;

/// <summary>
/// The compressed wrapper, on the raw file. The game finds it with DCXFileInterpreter (141FA41A0) and reads the headers in
/// 141F115B0. The compressed data itself is not unpacked here.
/// </summary>
public sealed class DcxGameReader : IGameFileReader
{
    private const uint Dcx = 0x44435800, Dcs = 0x44435300, Dcp = 0x44435000;

    public bool Handles(string name, GameFile file) => file.Has(0, 4) && Be(file, 0) == Dcx;

    private static uint Be(GameFile f, long o) => BinaryPrimitives.ReadUInt32BigEndian(f.Span(o, 4));

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (file.Length < 0x4C)                                          // 141F115E9
        {
            report.Fatal("DCX-Header", 0, "The compressed file is shorter than its own headers. The game refuses it.");
            return;
        }
        if (Be(file, 4) > 0x11000)                                       // 141FA41A0, 141F115B0
            report.Fatal("DCX-Header", 4, $"The compression header has version 0x{Be(file, 4):X}. The game refuses anything above 0x11000.");
        // The offsets in the header are not used for these two: the game expects them right here
        if (Be(file, 0x18) != Dcs || Be(file, 0x24) != Dcp)
        {
            report.Fatal("DCX-Header", 0x18, "The size and method blocks are not where the game expects them (0x18 and 0x24). It refuses the file.");
            return;
        }

        var method = Encoding.ASCII.GetString(file.Span(0x28, 4));
        int level = file.U8(0x30), variant = file.U8(0x31), oodle = report.Game.OodleLevels;
        // Each decoder looks at the method and level itself, and a file that none takes is refused (141F47DF0)
        var (known, levels) = method switch
        {
            "DFLT" or "EDGE" => (true, level is >= 1 and <= 9),          // 141F8E670, 141F90760
            "ZSTD" => (report.Game.Zstd, level is >= 1 and <= 22),                   // 141F91930
            "KRAK" => (oodle >= 0 && variant == 0, level <= oodle),                    // 142407CE0, for these four
            "MRMD" => (oodle >= 0 && variant == 1, level <= oodle),
            "SLKE" => (oodle >= 0 && variant == 2, level <= oodle),
            "LEVI" => (oodle >= 0 && variant == 3, level <= oodle),
            _ => (false, true),
        };
        if (!known)
            report.Fatal("DCX-Method", 0x28, $"The file is compressed with \"{method}\" (variant {variant}), which the game cannot unpack.");
        else if (!levels)
            report.Fatal("DCX-Level", 0x30, $"The file says it was compressed with {method} at level {level}. The game does not accept that level and refuses the file.");

        long dcpSize = Math.Max(0x20, Be(file, 0x2C)), dca = 0x24 + dcpSize;
        if (!file.Has(dca, 8))
        {
            report.Fatal("DCX-Data", 0x2C, "The method block runs past the end of the file. The game refuses it.");
            return;
        }
        long dcaSize = Math.Max(8, Be(file, dca + 4));
        var gap = (long)Be(file, 0x14) - Be(file, 0x10) - Be(file, dca + 4);   // 141F118F8: data starts after this gap
        if (gap < 0)
        {
            report.Fatal("DCX-Data", 0x10, "The header sizes do not add up, so the game cannot find where the compressed data starts. It refuses the file.");
            return;
        }
        var start = dca + dcaSize + gap;
        if (!file.Has(start, Be(file, 0x20)))
            report.Fatal("DCX-Data", 0x20, $"The header says there are 0x{Be(file, 0x20):X} bytes of compressed data, but only 0x{Math.Max(0, file.Length - start):X} are in the file. It cannot be unpacked in full.");
    }
}
