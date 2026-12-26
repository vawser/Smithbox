using System.Buffers.Binary;
using System.IO.Compression;

namespace Andre.Saves.AC6;

/// <summary>A compressed part of a save: four letters for its kind, a version, both sizes and the compressed data.</summary>
static class PackedPart
{
    const int HeaderSize = 0x10, MaxSize = 0x400000;

    /// <summary>Unpacks the part at the start of <paramref name="data"/>; <paramref name="stored"/> is its size there</summary>
    /// <exception cref="InvalidDataException">The part is damaged or of another kind</exception>
    public static byte[] Unpack(ReadOnlySpan<byte> data, ReadOnlySpan<byte> kind, out int stored)
    {
        if (data.Length < HeaderSize || !data.StartsWith(kind))
            throw Damaged();

        int packed = BinaryPrimitives.ReadInt32LittleEndian(data[8..]), size = BinaryPrimitives.ReadInt32LittleEndian(data[12..]);
        if (packed < 0 || packed > data.Length - HeaderSize || size is < 0 or > MaxSize)
            throw Damaged();

        stored = HeaderSize + packed;
        var content = new byte[size];
        using var zlib = new ZLibStream(new MemoryStream(data.Slice(HeaderSize, packed).ToArray()), CompressionMode.Decompress);
        try
        {
            zlib.ReadExactly(content);
        }
        catch (IOException e)      // too little data, or data the decompressor refuses
        {
            throw new InvalidDataException(Damaged().Message, e);
        }
        return content;
    }

    static InvalidDataException Damaged() => new("A compressed part of the save is damaged.");
}
