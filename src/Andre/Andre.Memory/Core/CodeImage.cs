using System.Buffers.Binary;

namespace Andre.Memory;

/// <summary>The executable sections of a loaded game, read once so that several signatures can be searched for.</summary>
public sealed class CodeImage
{
    readonly List<(uint Rva, byte[] Code)> sections = [];
    readonly nint imageBase;

    public CodeImage(IMemory memory)
    {
        imageBase = memory.ImageBase;
        var header = new byte[0x1000];
        if (!memory.TryRead(imageBase, header)) throw new MemoryAccessException(imageBase, header.Length, false);
        int pe = Int(header, 0x3C), count = BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(pe + 6)), table = pe + 24 + BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(pe + 20));
        for (int i = 0; i < count && table + (i + 1) * 40 <= header.Length; i++)
        {
            int section = table + i * 40;
            if ((Int(header, section + 36) & 0x20000000) == 0) continue;   // IMAGE_SCN_MEM_EXECUTE
            uint rva = (uint)Int(header, section + 12);
            // Protected builds leave holes that can't be read, so a section is read page by page into zeros
            var code = new byte[Int(header, section + 8)];
            for (int at = 0; at < code.Length; at += 0x10000)
            {
                var chunk = code.AsSpan(at, Math.Min(0x10000, code.Length - at));
                if (memory.TryRead(imageBase + (nint)rva + at, chunk)) continue;
                for (int page = 0; page < chunk.Length; page += 0x1000) memory.TryRead(imageBase + (nint)rva + at + page, chunk[page..Math.Min(page + 0x1000, chunk.Length)]);
            }
            sections.Add((rva, code));
        }
    }

    static int Int(byte[] data, int at) => BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at));

    /// <summary>The one address, relative to the image base, that every match of the signature refers to; null when there is none or they disagree</summary>
    public uint? Find(Signature signature)
    {
        uint? found = null;
        foreach (var (rva, code) in sections)
            foreach (int match in signature.Matches(code))
            {
                uint target = signature.Resolve(code, match, rva, imageBase);
                if (found != null && found != target) return null;
                found = target;
            }
        return found;
    }
}
