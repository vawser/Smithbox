using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace Andre.Memory.Saves;

/// <summary>
/// A game's save file with its entries decrypted. Checksums and encryption are redone on writing; without a change the
/// result is the file that was read, byte for byte.
/// </summary>
public sealed class SaveFile
{
    const int HeaderSize = 0x40, EntrySize = 0x20;

    readonly byte[] file;
    readonly List<(int Offset, int Size)> places = [];
    readonly List<SaveEntry> entries = [];

    public SaveFormat Format { get; }

    /// <summary>The parts of the save, in the order of the file</summary>
    public IReadOnlyList<SaveEntry> Entries => entries;

    SaveFile(SaveFormat format, byte[] file, string name)
    {
        Format = format;
        this.file = file;

        if (format.IsArchive)
            ReadArchive();
        else
            Add(name, 0, file.Length);
    }

    /// <summary>Reads a save file, also while the game has it open</summary>
    /// <exception cref="InvalidDataException">It isn't a save of this game, or a checksum doesn't match</exception>
    public static SaveFile Read(SaveFormat format, string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return new SaveFile(format, bytes, Path.GetFileName(path));
    }

    /// <summary>Reads a save file from memory. The bytes are copied.</summary>
    /// <exception cref="InvalidDataException">It isn't a save of this game, or a checksum doesn't match</exception>
    public static SaveFile Read(SaveFormat format, ReadOnlySpan<byte> bytes) => new(format, bytes.ToArray(), format.FileName);

    /// <summary>The entry with this name, such as "USER_DATA010"; null when there is none</summary>
    public SaveEntry? Find(string name) => entries.Find(e => e.Name == name);

    /// <summary>The whole file, with checksums and encryption redone</summary>
    public byte[] ToArray()
    {
        var result = (byte[])file.Clone();
        for (int i = 0; i < entries.Count; i++)
            entries[i].Store(result.AsSpan(places[i].Offset, places[i].Size));
        return result;
    }

    /// <summary>
    /// Writes the save file. The game must not be running: it would write its own state over it. The new file is complete
    /// before it takes the place of the old one, which is kept at <paramref name="backupPath"/> if that is given.
    /// </summary>
    public void Write(string path, string? backupPath = null)
    {
        path = Path.GetFullPath(path);
        var temporary = path + ".tmp";
        File.WriteAllBytes(temporary, ToArray());

        if (File.Exists(path))
            File.Replace(temporary, path, backupPath);
        else
            File.Move(temporary, path);
    }

    void ReadArchive()
    {
        if (file.Length < HeaderSize || !file.AsSpan(0, 4).SequenceEqual("BND4"u8))
            throw new InvalidDataException($"Not a {Format.Game} save file: it isn't a BND4 archive.");

        int count = Int32(0xC);
        if (Int32(0x20) != EntrySize || count < 0 || count > (file.Length - HeaderSize) / EntrySize)
            throw new InvalidDataException($"Not a {Format.Game} save file: its list of entries is damaged.");

        for (int i = 0; i < count; i++)
        {
            int at = HeaderSize + i * EntrySize;
            long size = BinaryPrimitives.ReadInt64LittleEndian(file.AsSpan(at + 8));
            uint offset = (uint)Int32(at + 0x10), name = (uint)Int32(at + 0x14);
            if (size < 0 || size > file.Length || offset + size > file.Length || name >= file.Length)
                throw new InvalidDataException($"Entry {i} of the {Format.Game} save lies outside the file: it is damaged.");

            Add(Name((int)name), (int)offset, (int)size);
        }

        if (Format.FirstSize > 0 && (entries.Count == 0 || entries[0].Data.Length != Format.FirstSize))
            throw new InvalidDataException($"Not a {Format.Game} save file: its first entry has another size.");
    }

    void Add(string name, int offset, int size)
    {
        entries.Add(new SaveEntry(Format, name, file.AsSpan(offset, size)));
        places.Add((offset, size));
    }

    // UTF-16, ended by a zero
    string Name(int offset)
    {
        var text = MemoryMarshal.Cast<byte, char>(file.AsSpan(offset));
        int end = text.IndexOf('\0');
        return new string(end < 0 ? text : text[..end]);
    }

    int Int32(int offset) => BinaryPrimitives.ReadInt32LittleEndian(file.AsSpan(offset));
}
