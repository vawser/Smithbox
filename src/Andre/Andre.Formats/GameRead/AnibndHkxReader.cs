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

    public bool Handles(string name, GameFile file) => AnibndFile.Handles(name, file);

    public void Check(string name, GameFile file, GameReadReport report)
    {
        if (!report.Game.HavokAnimations) return;
        HashSet<ulong>? known = null;
        var needs = new List<(ulong Id, string Name, long Offset)>();

        foreach (var f in AnibndFile.Read(file))
        {
            var (at, size) = (f.Data, f.Size);
            if (!file.Has(at, size) || size < 8) continue;

            // The IDs of animations start at 1,000,000,000 (1401B5BB0), in DSR they end at 999,999 (1405217C0)
            var animation = report.Game.FirstGeneration ? f.Id is >= 0 and < 1_000_000 : (uint)f.Id >= 1_000_000_000;
            if (report.Game.Havok.Packfile)
            {
                if (animation && file.U32(at) != HkxPackfile.Magic) // DS3 140827500 ignores the check for it (141571720)
                    report.Fatal("HKX-Magic", at, $"{f.Name} is not a Havok packfile, the only kind of animation the game reads. It will likely crash.");
                continue; // there are no compendiums
            }

            if (animation && !file.Span(at + 4, 4).SequenceEqual("TAG0"u8)) // 14170C820, 1416B3070
                report.Fatal("HKX-Magic", at, $"{f.Name} is not a Havok tagfile, the only kind of animation the game reads. It can't load it and will likely crash.");
            else if (f.Id == CompendiumFileId)
            {
                if (known == null && Find(file, at, size, "TCM0"u8, "TCID"u8) is { } ids)
                {
                    known = [];
                    for (var o = ids.At; o + 8 <= ids.At + ids.Size; o += 8) known.Add((ulong)file.I64(o));
                }
            }
            else if (Find(file, at, size, "TAG0"u8, "TCRF"u8) is { Size: >= 8 } reference)
            {
                needs.Add(((ulong)file.I64(reference.At), f.Name, reference.At));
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
