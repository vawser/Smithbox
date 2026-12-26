using System.Runtime.InteropServices;

namespace Andre.Saves;

/// <summary>Walks over an entry, in the order the game writes it, and notes where each part starts.</summary>
sealed class SaveReader(SaveEntry entry, int start, int end)
{
    /// <summary>Walks over the whole entry</summary>
    public SaveReader(SaveEntry entry) : this(entry, 0, entry.Data.Length) { }

    /// <summary>Walks over one part of the entry; nothing outside it is read</summary>
    public SaveReader(SaveEntry entry, SavedRange part) : this(entry, part.Offset, part.Offset + part.Length) { }

    public int Position { get; private set; } = start;

    /// <summary>Whether the part is used up</summary>
    public bool IsAtEnd => Position == end;

    /// <summary>Passes over <paramref name="size"/> bytes and gives their offset</summary>
    public int Skip(long size)
    {
        if (size < 0 || size > end - Position)
            throw new InvalidDataException($"{entry.Name} has a part that doesn't fit at 0x{Position:X}: it is damaged, or from an unknown version.");

        int offset = Position;
        Position += (int)size;
        return offset;
    }

    public unsafe int Skip<T>(int count = 1) where T : unmanaged => Skip((long)count * sizeof(T));

    /// <summary>The number at the current position, which is passed over</summary>
    public int Int32() => entry.Read<int>(Skip(4));

    /// <summary>A part that starts with its size: gives the content after the size</summary>
    public SavedRange Sized()
    {
        int size = Int32();
        return new SavedRange(Skip(size), size);
    }

    /// <summary>A part of the menus: a type, a version and the size, then the content</summary>
    public SavedRange Menu()
    {
        Skip(4);
        return Sized();
    }
}

/// <summary>A part of an entry</summary>
readonly record struct SavedRange(int Offset, int Length);

static class SaveEntryExtensions
{
    /// <summary>The value at an offset, to read and change in place</summary>
    public static ref T At<T>(this SaveEntry entry, int offset) where T : unmanaged => ref MemoryMarshal.AsRef<T>(entry.Data[offset..]);

    /// <summary>Consecutive values from an offset, to read and change in place</summary>
    public static unsafe Span<T> Many<T>(this SaveEntry entry, int offset, int count) where T : unmanaged =>
        MemoryMarshal.Cast<byte, T>(entry.Data.Slice(offset, count * sizeof(T)));

    public static Span<byte> Bytes(this SaveEntry entry, SavedRange range) => entry.Data.Slice(range.Offset, range.Length);
}
