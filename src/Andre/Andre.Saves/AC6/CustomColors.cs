using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>A color in the order the save has it.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedColor
{
    public byte R;
    public byte G;
    public byte B;
    public byte A;
}

/// <summary>The player's own colors: entry 1.</summary>
public sealed class CustomColors
{
    readonly SaveEntry entry;
    readonly SavedRange parts, patterns;

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static CustomColors? Open(SaveEntry entry) => entry.Read<int>(0) is 0 or -1 ? null : new CustomColors(entry);

    CustomColors(SaveEntry entry)
    {
        this.entry = entry;
        var sections = SavedSection.ReadList(entry.Data, 0, entry.Data.Length, out _);
        parts = Read(sections.Get("PartColorset", 8));
        patterns = Read(sections.Get("CamoColorset", 8));
    }

    SavedRange Read(SavedSection section)
    {
        long count = entry.Read<long>(section.Offset);
        if (count < 0 || count > (section.Length - 8) / 4)
            throw new InvalidDataException($"{entry.Name} has damaged data ({section.Name}), or is from an unknown version.");
        return new SavedRange(section.Offset + 8, (int)count);
    }

    /// <summary>Colors for parts</summary>
    public Span<SavedColor> PartColors => entry.Many<SavedColor>(parts.Offset, parts.Length);

    /// <summary>Colors for camouflage patterns</summary>
    public Span<SavedColor> PatternColors => entry.Many<SavedColor>(patterns.Offset, patterns.Length);
}
