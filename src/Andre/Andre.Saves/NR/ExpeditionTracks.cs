using System.Buffers.Binary;
using System.IO.Compression;

namespace Andre.Saves.NR;

/// <summary>
/// The recorded course of the last expeditions, such as the ways the players walked: entry 12. Track i belongs to
/// <see cref="Profile.Expeditions"/>[i] if <see cref="RunIdOf"/> gives the same number; otherwise it is left over from an earlier one.
/// The content is given as bytes; the rest of it isn't taken apart.
/// </summary>
public sealed class ExpeditionTracks
{
    public const int Count = 100;
    const int HeaderSize = 0x10, PlaceSize = 0x8C04, MaxSize = 0x32000;

    readonly SaveEntry entry;

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static ExpeditionTracks? Open(SaveEntry entry)
    {
        if (entry.Read<int>(0) is 0 or -1)
            return null;
        if (!entry.Data[..4].SequenceEqual("RSLT"u8) || entry.Data.Length < HeaderSize + Count * PlaceSize)
            throw new InvalidDataException($"{entry.Name} isn't the entry with the tracks of expeditions, or it is damaged.");

        return new ExpeditionTracks(entry);
    }

    ExpeditionTracks(SaveEntry entry) => this.entry = entry;

    /// <summary>A track as it is stored: a DCX file, or nothing</summary>
    /// <exception cref="InvalidDataException">The track is damaged</exception>
    public ReadOnlySpan<byte> GetCompressed(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        int start = HeaderSize + index * PlaceSize;
        int size = entry.Read<int>(start);
        if (size is < 0 or > PlaceSize - 4)
            throw Damaged(index);

        return entry.Data.Slice(start + 4, size);
    }

    /// <summary>The content of a track; empty when there is none</summary>
    /// <exception cref="InvalidDataException">The track is damaged</exception>
    public byte[] Decompress(int index)
    {
        const int SizeOffset = 0x1C, ContentOffset = 0x4C;
        var stored = GetCompressed(index);
        if (stored.Length == 0)
            return [];
        if (stored.Length < ContentOffset || !stored.StartsWith("DCX\0"u8) || !stored[0x28..].StartsWith("DFLT"u8))
            throw Damaged(index);

        int size = BinaryPrimitives.ReadInt32BigEndian(stored[SizeOffset..]);
        if (size is < 0 or > MaxSize)
            throw Damaged(index);

        var content = new byte[size];
        using var zlib = new ZLibStream(new MemoryStream(stored[ContentOffset..].ToArray()), CompressionMode.Decompress);
        try
        {
            zlib.ReadExactly(content);
        }
        catch (EndOfStreamException e)
        {
            throw new InvalidDataException(Damaged(index).Message, e);
        }
        return content;
    }

    /// <summary><see cref="ExpeditionRecord.RunId"/> of the expedition a track is from</summary>
    /// <param name="content">What <see cref="Decompress"/> gives, not empty</param>
    public static int RunIdOf(ReadOnlySpan<byte> content) => BinaryPrimitives.ReadInt32LittleEndian(content[4..]);

    InvalidDataException Damaged(int index) => new($"{entry.Name} has a damaged track ({index}).");
}
