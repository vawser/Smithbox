using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>An emblem or decal image made of layers, unpacked. This is a copy: changes to it aren't in the save.</summary>
public sealed class EmblemImage
{
    static ReadOnlySpan<byte> Kind => "EMBC"u8;

    readonly byte[] data;
    readonly List<SavedSection> sections;

    EmblemImage(byte[] data, List<SavedSection> sections)
    {
        this.data = data;
        this.sections = sections;
    }

    internal static EmblemImage Unpack(ReadOnlySpan<byte> packed) => Unpack(packed, out _);

    internal static EmblemImage Unpack(ReadOnlySpan<byte> packed, out int stored)
    {
        var data = PackedPart.Unpack(packed, Kind, out stored);
        return new EmblemImage(data, SavedSection.ReadList(data, 0, data.Length, out _));
    }

    /// <summary>An image that is stored without compression within an AC design</summary>
    internal static EmblemImage Read(byte[] data, int offset, int limit, out int next) =>
        new(data, SavedSection.ReadList(data, offset, limit, out next));

    /// <summary>ID the image was shared with, empty when it wasn't</summary>
    public string ShareId => SavedText.Get(MemoryMarshal.Cast<byte, ushort>(Section("UgcID")));

    /// <summary>Account of the player who made it, 0 when the save doesn't say so</summary>
    public ulong CreatorId => Section("CreatorID") is { Length: >= 8 } id ? MemoryMarshal.Read<ulong>(id) : 0;

    /// <summary>When it was made</summary>
    public SavedDate Date => Section("DateTime") is { Length: >= 16 } date ? MemoryMarshal.Read<SavedDate>(date) : default;

    /// <summary>The layers of the image as bytes, not taken apart</summary>
    public ReadOnlySpan<byte> Layers => Section("Image");

    ReadOnlySpan<byte> Section(string name) => sections.Find(name) is var section ? data.AsSpan(section.Offset, section.Length) : [];
}
