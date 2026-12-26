using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>The parts, colors, decals and markings of an AC, unpacked. This is a copy: changes to it aren't in the save.</summary>
public sealed class AcDesign
{
    static ReadOnlySpan<byte> Kind => "ASMC"u8;

    const int PartCount = 16;

    readonly byte[] data;
    readonly List<SavedSection> sections;

    AcDesign(byte[] data)
    {
        this.data = data;
        sections = SavedSection.ReadList(data, 0, data.Length, out _);
        sections.Get("Assemble", PartCount * 4);
        Images = ReadImages();
    }

    internal static AcDesign Unpack(ReadOnlySpan<byte> packed) => new(PackedPart.Unpack(packed, Kind, out _));

    /// <summary>ID the design was shared with, empty when it wasn't</summary>
    public string ShareId => Text("UgcID");

    /// <summary>Name of the saved design, empty for an AC in use</summary>
    public string DesignName => Text("DataName");

    public string AcName => Text("AcName");

    /// <summary>
    /// Item ID of each part, with its category in the top four bits, -1 for none: 0 head, 1 core, 2 arms, 3 legs, 4 booster, 5 generator, 6
    /// FCS, 8 left arm, 9 right arm, 10 left back, 11 right back, 15 expansion
    /// </summary>
    public ReadOnlySpan<uint> PartIds => MemoryMarshal.Cast<byte, uint>(Section("Assemble"))[..PartCount];

    /// <summary>Colors and patterns as bytes, not taken apart</summary>
    public ReadOnlySpan<byte> Coloring => Section("Coloring");

    /// <summary>Decals as bytes, not taken apart</summary>
    public ReadOnlySpan<byte> Decals => Section("Decal");

    /// <summary>Markings as bytes, not taken apart</summary>
    public ReadOnlySpan<byte> Markings => Section("Marking");

    /// <summary>The player's own images that <see cref="Decals"/> and <see cref="Markings"/> use, by the number they use them with</summary>
    public IReadOnlyDictionary<int, EmblemImage> Images { get; }

    Dictionary<int, EmblemImage> ReadImages()
    {
        var images = new Dictionary<int, EmblemImage>();
        var part = sections.Find("UserImage");
        if (part.Length == 0)
            return images;

        int offset = part.Offset, end = part.Offset + part.Length;
        for (int count = Number(); count > 0; count--)
        {
            int id = Number();
            images[id] = EmblemImage.Read(data, offset, end, out offset);
        }
        return images;

        int Number()
        {
            if (end - offset < 4)
                throw new InvalidDataException("The images of an AC design are damaged.");
            offset += 4;
            return MemoryMarshal.Read<int>(data.AsSpan(offset - 4));
        }
    }

    string Text(string name) => SavedText.Get(MemoryMarshal.Cast<byte, ushort>(Section(name)));

    ReadOnlySpan<byte> Section(string name) => sections.Find(name) is var section ? data.AsSpan(section.Offset, section.Length) : [];

    public override string ToString() => AcName;
}
