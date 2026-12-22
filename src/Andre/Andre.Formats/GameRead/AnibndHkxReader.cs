#nullable enable

using System.Buffers.Binary;

namespace Andre.Formats.GameRead;

/// <summary>
/// What only shows with the whole ANIBND: whether the compendium the game loads (binder ID 7000000, 140CCF640) has the types
/// each Havok file asks for by ID (1416B09B0). The files themselves are left to HkxGameReader.
/// </summary>
public sealed class AnibndHkxReader : IGameFileReader
{
    private const int CompendiumFileId = 7_000_000;

    public bool Handles(string name, GameFile file) =>
        name.Contains(".anibnd", StringComparison.OrdinalIgnoreCase) && file.Length >= 0x40 && file.U32(0) == 0x34444E42
        && file.U8(0x31) == 0x74 && file.I64(0x20) == 0x24; // every ER binder; others are not for this reader

    public void Check(string name, GameFile file, GameReadReport report)
    {
        var count = file.U32(0xC);
        if (!file.Has(0x40, count * 0x24L)) return;

        HashSet<ulong>? known = null;
        var needs = new List<(ulong Id, string Name, long Offset)>();

        for (var i = 0L; i < count; i++)
        {
            var entry = 0x40 + i * 0x24;
            long at = file.U32(entry + 0x18), size = file.I64(entry + 0x10);
            var nameAt = file.U32(entry + 0x20);
            if (!file.Has(at, size) || size < 8) continue;

            // The IDs of animations start at 1,000,000,000 (1401B5BB0)
            if (file.U32(entry + 0x1C) >= 1_000_000_000 && !file.Span(at + 4, 4).SequenceEqual("TAG0"u8)) // 14170C820, 1416B3070
                report.Fatal("HKX-Magic", at, $"{Name(file, nameAt, i)} is not a Havok tagfile, the only kind of animation the game reads. It can't load it and will likely crash.");
            else if (file.I32(entry + 0x1C) == CompendiumFileId)
            {
                if (known == null && Find(file, at, size, "TCM0"u8, "TCID"u8) is { } ids)
                {
                    known = [];
                    for (var o = ids.At; o + 8 <= ids.At + ids.Size; o += 8) known.Add((ulong)file.I64(o));
                }
            }
            else if (Find(file, at, size, "TAG0"u8, "TCRF"u8) is { Size: >= 8 } reference)
            {
                needs.Add(((ulong)file.I64(reference.At), Name(file, nameAt, i), reference.At));
            }
        }

        foreach (var (id, hkx, offset) in needs)
        {
            // "Compendium with signature {} needed to load". Every load that is tried fails, and the game uses the result anyway.
            if (known == null)
                report.Fatal("HKX-CompendiumMissing", offset, $"{hkx} takes its data types from a compendium, and this archive has none with the file ID {CompendiumFileId}. The game can't load it and will likely crash.");
            else if (!known.Contains(id))
                report.Fatal("HKX-CompendiumMissing", offset, $"{hkx} was made for another character's compendium (ID {id:X16}), which this archive's compendium doesn't include. The game can't load it and will likely crash.");
        }
    }

    /// <summary>The ID of the compendium a Havok file takes its types from, or null if it has its own</summary>
    public static ulong? CompendiumNeeded(byte[] hkx) =>
        hkx.Length >= 8 && Find(new GameFile(hkx), 0, hkx.Length, "TAG0"u8, "TCRF"u8) is { Size: >= 8 } reference
            ? BinaryPrimitives.ReadUInt64LittleEndian(hkx.AsSpan((int)reference.At)) : null;

    /// <summary>Whether the compendium has the types that go by the ID</summary>
    public static bool CompendiumHas(byte[] compendium, ulong id)
    {
        if (compendium.Length < 8 || Find(new GameFile(compendium), 0, compendium.Length, "TCM0"u8, "TCID"u8) is not { } ids)
            return false;

        for (var o = ids.At; o + 8 <= ids.At + ids.Size; o += 8)
        {
            if (BinaryPrimitives.ReadUInt64LittleEndian(compendium.AsSpan((int)o)) == id)
                return true;
        }

        return false;
    }

    private static string Name(GameFile file, uint at, long index)
    {
        if (!file.Has(at, 2)) return $"File {index}";
        var path = file.Utf16(at);
        return path[(path.LastIndexOfAny(['\\', '/']) + 1)..];
    }

    /// <summary>The content of a section directly inside the root section. Sizes are big endian, with two flag bits.</summary>
    private static (long At, long Size)? Find(GameFile file, long at, long size, ReadOnlySpan<byte> root, ReadOnlySpan<byte> id)
    {
        if (!file.Span(at + 4, 4).SequenceEqual(root)) return null;

        for (var o = at + 8; o + 8 <= at + size;)
        {
            long length = BinaryPrimitives.ReadUInt32BigEndian(file.Span(o, 4)) & 0x3FFFFFFF;
            if (length < 8 || o + length > at + size) return null; // HkxGameReader reports it
            if (file.Span(o + 4, 4).SequenceEqual(id)) return (o + 8, length - 8);
            o += length;
        }

        return null;
    }
}
