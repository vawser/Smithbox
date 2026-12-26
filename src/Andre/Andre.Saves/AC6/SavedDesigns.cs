namespace Andre.Saves.AC6;

/// <summary>AC designs saved in one of the five tabs of the garage: entries 2 to 6.</summary>
public sealed class SavedDesigns
{
    const int HeaderSize = 0x10, CountOffset = 0xC;

    readonly SaveEntry entry;

    /// <summary>Opens a tab; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static SavedDesigns? Open(SaveEntry entry) => entry.IsEmpty || entry.Read<int>(0) == -1 ? null : new SavedDesigns(entry);

    SavedDesigns(SaveEntry entry)
    {
        this.entry = entry;
        var designs = new List<SavedDesign>();
        int next = HeaderSize;
        for (int count = entry.Read<int>(CountOffset); count > 0; count--)
            designs.Add(new SavedDesign(entry, SavedSection.ReadList(entry.Data, next, entry.Data.Length, out next)));
        Designs = designs;
    }

    public IReadOnlyList<SavedDesign> Designs { get; }

    public override string ToString() => $"{entry.Name}: {Designs.Count}";
}

/// <summary>A saved AC design with its preview.</summary>
public sealed class SavedDesign
{
    const int ThumbnailHeader = 0x18;

    readonly SaveEntry entry;
    readonly SavedSection design, thumbnail, creator;
    readonly int date;

    internal SavedDesign(SaveEntry entry, List<SavedSection> sections)
    {
        this.entry = entry;
        date = sections.Get("DateTime", 16).Offset;
        design = sections.Get("Design");
        thumbnail = sections.Find("Thumbnail");
        creator = sections.Find("CreatorID");
    }

    /// <summary>When it was saved</summary>
    public ref SavedDate Date => ref entry.At<SavedDate>(date);

    /// <summary>Account of the player who made it, 0 when the save doesn't say so</summary>
    public ulong CreatorId => creator.Length >= 8 ? entry.Read<ulong>(creator.Offset) : 0;

    /// <summary>Unpacks the design</summary>
    /// <exception cref="InvalidDataException">The design is damaged</exception>
    public AcDesign GetDesign() => AcDesign.Unpack(entry.Bytes(design.Range));

    public int ThumbnailWidth => thumbnail.Length >= ThumbnailHeader ? entry.Read<int>(thumbnail.Offset + 8) : 0;
    public int ThumbnailHeight => thumbnail.Length >= ThumbnailHeader ? entry.Read<int>(thumbnail.Offset + 12) : 0;

    /// <summary>The preview, compressed for graphics cards in blocks of 4 by 4 pixels with 16 bytes each; the blocks look like BC7</summary>
    public Span<byte> Thumbnail =>
        thumbnail.Length >= ThumbnailHeader ? entry.Data.Slice(thumbnail.Offset + ThumbnailHeader, thumbnail.Length - ThumbnailHeader) : [];
}
