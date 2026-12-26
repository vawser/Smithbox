namespace Andre.Saves.ER;

/// <summary>A part of the menu or network data: these are lists of parts, each with a type, a version and a size.</summary>
public sealed class SavedChunk
{
    readonly SaveEntry entry;

    internal SavedChunk(SaveEntry entry, int type, int version, SavedRange content)
    {
        this.entry = entry;
        Type = type;
        Version = version;
        Content = content;
    }

    public int Type { get; }
    public int Version { get; }
    internal SavedRange Content { get; }

    public Span<byte> Data => entry.Bytes(Content);

    internal List<SavedChunk> Children() => Read(entry, Content);

    /// <summary>Offset of a structure that is all of this part, apart from up to 7 bytes in front that align it</summary>
    internal unsafe int Single<T>() where T : unmanaged
    {
        int padding = Content.Length - sizeof(T);
        if (padding is < 0 or > 7)
            throw new InvalidDataException($"{entry.Name} has a part of type {Type} with an unexpected size (0x{Content.Length:X}).");

        return Content.Offset + padding;
    }

    /// <exception cref="InvalidDataException">The list is damaged</exception>
    internal static List<SavedChunk> Read(SaveEntry entry, SavedRange range)
    {
        const int HeaderSize = 8, End = 0xFFFF;
        var chunks = new List<SavedChunk>();
        long at = 0;
        while (at + HeaderSize <= range.Length)
        {
            int header = range.Offset + (int)at;
            int type = entry.Read<ushort>(header);
            if (type == End)
                return chunks;

            int size = entry.Read<int>(header + 4);
            if (size < 0 || size > range.Length - at - HeaderSize)
                break;

            chunks.Add(new SavedChunk(entry, type, entry.Read<ushort>(header + 2), new SavedRange(header + HeaderSize, size)));
            at = (at + HeaderSize + size + 3) & ~3L;
        }

        // An empty part has no end marker either
        if (range.Length == 0)
            return chunks;

        throw new InvalidDataException($"{entry.Name} has a list without an end at 0x{range.Offset:X}: it is damaged.");
    }
}

/// <summary>Structures of one kind that aren't next to each other in the entry. Each is given by reference, to read and change in place.</summary>
public sealed class SavedRecords<T> where T : unmanaged
{
    readonly SaveEntry entry;
    readonly int[] offsets;

    internal SavedRecords(SaveEntry entry, IEnumerable<int> offsets)
    {
        this.entry = entry;
        this.offsets = [.. offsets];
    }

    public int Count => offsets.Length;
    public ref T this[int index] => ref entry.At<T>(offsets[index]);
}
