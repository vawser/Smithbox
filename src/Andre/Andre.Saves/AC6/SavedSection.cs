using System.Buffers.Binary;
using System.Text;

namespace Andre.Saves.AC6;

/// <summary>
/// A named part of an Armored Core VI save. The game writes most of its saves as a list of these: a name, the size, a version and the
/// content, which can be such a list again.
/// </summary>
/// <param name="Name">Name the game gives it</param>
/// <param name="Version">Version of the content's structure</param>
/// <param name="Offset">Where the content starts, in the data the section was read from</param>
/// <param name="Length">Size of the content</param>
public readonly record struct SavedSection(string Name, int Version, int Offset, int Length)
{
    const int NameSize = 16, HeaderSize = 0x20;
    const string Begin = "---- begin ----", End = "----  end  ----";

    /// <summary>Reads a list of sections from <paramref name="offset"/> up to its end mark, which has to come before
    /// <paramref name="limit"/>; <paramref name="next"/> is where the data after the list starts</summary>
    /// <exception cref="InvalidDataException">There is no complete list</exception>
    internal static List<SavedSection> ReadList(ReadOnlySpan<byte> data, int offset, int limit, out int next)
    {
        var sections = new List<SavedSection>();
        next = offset;
        if (Read(data, ref next, limit).Name != Begin)
            throw Damaged(offset);

        while (Read(data, ref next, limit) is var section && section.Name != End)
            sections.Add(section);
        return sections;
    }

    static SavedSection Read(ReadOnlySpan<byte> data, ref int offset, int limit)
    {
        if (offset < 0 || limit > data.Length || limit - offset < HeaderSize)
            throw Damaged(offset);

        var header = data.Slice(offset, HeaderSize);
        int nameLength = header[..NameSize].IndexOf((byte)0);
        int size = BinaryPrimitives.ReadInt32LittleEndian(header[NameSize..]);
        int content = offset + HeaderSize;
        if (nameLength <= 0 || size < 0 || size > limit - content)
            throw Damaged(offset);

        offset = content + size;
        return new SavedSection(Encoding.ASCII.GetString(header[..nameLength]), BinaryPrimitives.ReadInt32LittleEndian(header[(NameSize + 4)..]), content, size);
    }

    internal SavedRange Range => new(Offset, Length);

    static InvalidDataException Damaged(int offset) => new($"There is no complete list of sections at 0x{offset:X}: the data is damaged, or from an unknown version.");
}

/// <summary>Sections by name</summary>
static class SavedSections
{
    /// <summary>The section with this name; an empty one when there is none</summary>
    public static SavedSection Find(this List<SavedSection> sections, string name)
    {
        foreach (var section in sections)
            if (section.Name == name)
                return section;
        return new SavedSection(name, 0, 0, 0);
    }

    /// <summary>The section with this name, which has to have at least <paramref name="size"/> bytes</summary>
    public static SavedSection Get(this List<SavedSection> sections, string name, int size = 0)
    {
        foreach (var section in sections)
            if (section.Name == name && section.Length >= size)
                return section;
        throw new InvalidDataException($"The part {name} is missing or too short: the save is damaged, or from an unknown version.");
    }
}

/// <summary>A list in an entry: the number of its values, then the values</summary>
readonly record struct SavedList(int Offset, int Count)
{
    /// <summary>Reads a list and passes over it</summary>
    public static unsafe SavedList Read<T>(SaveReader reader) where T : unmanaged
    {
        int count = reader.Int32();
        return new SavedList(reader.Skip((long)count * sizeof(T)), count);
    }

    public static SavedList Read<T>(SaveEntry entry, SavedSection section) where T : unmanaged => Read<T>(new SaveReader(entry, section.Range));

    public Span<T> In<T>(SaveEntry entry) where T : unmanaged => entry.Many<T>(Offset, Count);
}
