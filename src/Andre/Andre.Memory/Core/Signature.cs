using System.Buffers.Binary;
using System.Globalization;

namespace Andre.Memory;

/// <summary>
/// Code that refers to an address, found by its bytes rather than its place. A signature often survives a game update that
/// moves everything, so it can find a singleton again in a build the layouts weren't traced from.
/// </summary>
/// <param name="Pattern">Bytes in hexadecimal, with ?? for any byte: "48 8B 05 ?? ?? ?? ??"</param>
/// <param name="Operand">Where in the pattern the four address bytes are</param>
/// <param name="End">Where the instruction ends, which a 64-bit address is relative to; 0 when the bytes are the address itself (32-bit games)</param>
public sealed record Signature(string Pattern, int Operand, int End)
{
    readonly (byte Value, bool Any)[] bytes = [.. Pattern.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(b => b == "??" ? ((byte)0, true) : (byte.Parse(b, NumberStyles.HexNumber), false))];

    /// <summary>Every place in <paramref name="code"/> that matches</summary>
    public List<int> Matches(ReadOnlySpan<byte> code)
    {
        // The search looks for the longest run without wildcards, then checks the rest
        int start = 0, length = 0;
        for (int i = 0, run = 0; i < bytes.Length; i++)
        {
            run = bytes[i].Any ? 0 : run + 1;
            if (run > length) (start, length) = (i - run + 1, run);
        }
        var found = new List<int>();
        if (length == 0) return found;
        var anchor = bytes.AsSpan(start, length).ToArray().Select(b => b.Value).ToArray();
        for (int from = 0; ;)
        {
            int at = code[from..].IndexOf(anchor);
            if (at < 0) return found;
            int begin = from + at - start;
            from += at + 1;
            if (begin < 0 || begin + bytes.Length > code.Length) continue;
            bool same = true;
            for (int i = 0; i < bytes.Length && same; i++) same = bytes[i].Any || bytes[i].Value == code[begin + i];
            if (same) found.Add(begin);
        }
    }

    /// <summary>The address, relative to the image base, that the matched code refers to</summary>
    /// <param name="code">The section that was searched</param>
    /// <param name="match">One of <see cref="Matches"/></param>
    /// <param name="codeRva">Where the section is, relative to the image base</param>
    /// <param name="imageBase">Where the game is loaded</param>
    public uint Resolve(ReadOnlySpan<byte> code, int match, uint codeRva, nint imageBase)
    {
        int operand = BinaryPrimitives.ReadInt32LittleEndian(code[(match + Operand)..]);
        return End == 0 ? (uint)((uint)operand - (long)imageBase) : (uint)(codeRva + match + End + operand);
    }
}
