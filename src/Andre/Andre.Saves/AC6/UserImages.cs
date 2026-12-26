namespace Andre.Saves.AC6;

/// <summary>Emblem images the player keeps: entry 7. There are two lists; which images go to which wasn't traced.</summary>
public sealed class UserImages
{
    const int HeaderSize = 0x10;

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static UserImages? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new UserImages(entry);

    UserImages(SaveEntry entry)
    {
        var reader = new SaveReader(entry);
        reader.Skip(HeaderSize);
        First = ReadList(entry, reader);
        Second = ReadList(entry, reader);
    }

    static List<EmblemImage> ReadList(SaveEntry entry, SaveReader reader)
    {
        var images = new List<EmblemImage>();
        for (int count = reader.Int32(); count > 0; count--)
        {
            images.Add(EmblemImage.Unpack(entry.Data[reader.Position..], out int stored));
            reader.Skip(stored);
        }
        return images;
    }

    public IReadOnlyList<EmblemImage> First { get; }

    /// <summary>In the save examined, this list has an image made by another player</summary>
    public IReadOnlyList<EmblemImage> Second { get; }
}
