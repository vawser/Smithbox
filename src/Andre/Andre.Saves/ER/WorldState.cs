using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>What is saved about the characters or assets of one map</summary>
public sealed class SavedMapBlock<T> where T : unmanaged
{
    readonly SaveEntry entry;
    readonly int offset, count;

    internal SavedMapBlock(SaveEntry entry, uint mapId, int total, int offset, int count)
    {
        this.entry = entry;
        this.offset = offset;
        this.count = count;
        MapId = mapId;
        Total = total;
    }

    /// <summary>Packed ID of the map</summary>
    public uint MapId { get; }

    /// <summary>How many characters or assets the map has. Only those that changed have an entry.</summary>
    public int Total { get; }

    public Span<T> Entries => entry.Many<T>(offset, count);
}

/// <summary>A character of the world whose state is kept until the world resets.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedCharacterState
{
    /// <summary>All of it: bit 0 dead, bit 1 unknown, bits 2-15 instance number, bits 16-29 model number, bit 30 has a map part</summary>
    public uint Value;

    /// <summary>The character is dead, and is killed again on loading</summary>
    public bool IsDead
    {
        readonly get => (Value & 1) != 0;
        set => Value = value ? Value | 1 : Value & ~1u;
    }

    public readonly int InstanceNumber => (int)(Value >> 2 & 0x3FFF);
    public readonly int ModelNumber => (int)(Value >> 16 & 0x3FFF);

    /// <summary>Name of the map part, such as c3000_9123</summary>
    public readonly string PartName => $"c{ModelNumber:D4}_{InstanceNumber:D4}";
}

/// <summary>An asset whose state is kept until the world resets.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedAssetState
{
    /// <summary>The state in the lowest 15 bits, then the instance number (17 bits) and the model number (32 bits)</summary>
    public ulong Value;

    public bool IsBroken
    {
        readonly get => (Value & 1) != 0;
        set => Value = value ? Value | 1 : Value & ~1ul;
    }

    /// <summary>The item of the asset, such as a plant, was picked up</summary>
    public bool IsPickedUp
    {
        readonly get => (Value & 2) != 0;
        set => Value = value ? Value | 2 : Value & ~2ul;
    }

    /// <summary>As <see cref="IsPickedUp"/>, but kept apart for a second state of the asset. When the game uses that isn't known.</summary>
    public bool IsPickedUpInSecondState
    {
        readonly get => (Value & 4) != 0;
        set => Value = value ? Value | 4 : Value & ~4ul;
    }

    public readonly int InstanceNumber => AssetName.Instance(Value);

    /// <summary>Name of the map part, such as AEG003_517_2004</summary>
    public readonly string PartName => AssetName.Of(Value);
}

/// <summary>An asset whose item was picked up at some time. Unlike <see cref="SavedAssetState"/>, this isn't about the item being back.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedPickedAsset
{
    /// <summary>The state in the lowest 15 bits, then the instance number (17 bits) and the model number (32 bits)</summary>
    public ulong Value;

    /// <summary>The item was picked up before. The asset then gives the item lot meant for later times.</summary>
    public bool WasPickedUp
    {
        readonly get => (Value & 1) != 0;
        set => Value = value ? Value | 1 : Value & ~1ul;
    }

    public readonly int InstanceNumber => AssetName.Instance(Value);

    /// <summary>Name of the map part, such as AEG099_657_9001</summary>
    public readonly string PartName => AssetName.Of(Value);
}

static class AssetName
{
    const int FirstModel = 10_000_000;

    public static int Instance(ulong value) => (int)(value >> 15 & 0x1FFFF);

    public static string Of(ulong value)
    {
        int model = (int)(value >> 32) - FirstModel;
        return $"AEG{model / 1000:D3}_{model % 1000:D3}_{Instance(value):D4}";
    }
}

/// <summary>A list of maps kept for one map. What the game uses it for isn't known.</summary>
/// <param name="MapId">Packed ID of the map the list is for</param>
/// <param name="MapIds">Packed IDs of the maps in it</param>
public sealed record SavedMapList(uint MapId, uint[] MapIds);

/// <summary>A position of a decal, in eighths of a metre</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedDecalPosition
{
    /// <summary>The factor the game multiplies with</summary>
    const float Scale = 7.999756f;

    public short X, Y, Z;

    /// <summary>In metres</summary>
    public Vector3 Position
    {
        readonly get => new(X / Scale, Y / Scale, Z / Scale);
        set => (X, Y, Z) = (Pack(value.X), Pack(value.Y), Pack(value.Z));
    }

    static short Pack(float metres) => checked((short)MathF.Round(metres * Scale));
}

/// <summary>A decal in the world, such as a blood splatter. It has three transforms; what each is for isn't known.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedDecal
{
    /// <summary>DecalParam row</summary>
    public int DecalId;
    public SavedDecalPosition Position1, Position2, Position3;
    public byte Unk_16;
    public byte Unk_17;

    /// <summary>Packed: X in bits 0-10, Y in bits 11-21, Z in bits 22-31</summary>
    public uint Rotation1, Rotation2, Rotation3;
    public uint Unk_24;
}

partial class CharacterSlot
{
    IReadOnlyList<SavedMapList>? mapLists;
    IReadOnlyList<SavedMapBlock<SavedCharacterState>>? characterStates;
    IReadOnlyList<SavedMapBlock<SavedAssetState>>? assetStates;
    IReadOnlyList<SavedMapBlock<SavedPickedAsset>>? pickedAssets;

    /// <summary>Lists of maps, mostly empty. A copy: changes to it aren't saved.</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapList> MapLists => mapLists ??= ReadMapLists();

    /// <summary>Characters whose state is kept, by map: mostly the dead ones</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedCharacterState>> CharacterStates => characterStates ??= ReadCharacterStates();

    /// <summary>Broken assets and those whose item was picked up, by map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedAssetState>> AssetStates => assetStates ??= ReadAssets<SavedAssetState>(assets, 0x47454F4D);

    /// <summary>Assets whose item was picked up at some time, by map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedPickedAsset>> PickedAssets => pickedAssets ??= ReadAssets<SavedPickedAsset>(pickedAssetRange, 0x47454F46);

    /// <summary>Decals around the character, with positions relative to a map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public unsafe Span<SavedDecal> Decals
    {
        get
        {
            if (stage.Length == 0)
                return [];

            int count = stage.Length < 4 ? -1 : entry.Read<int>(stage.Offset);
            if (count < 0 || (long)count * sizeof(SavedDecal) > stage.Length - 4)
                throw Damaged(stage, 0);

            return entry.Many<SavedDecal>(stage.Offset + 4, count);
        }
    }

    List<SavedMapList> ReadMapLists()
    {
        var result = new List<SavedMapList>();
        if (field.Length == 0)
            return result;

        int at = 0;
        int count = (int)Next();
        for (int i = 0; i < count; i++)
        {
            uint map = Next();
            uint size = Next();
            if (size > (field.Length - at) / 4)
                throw Damaged(field, at);

            result.Add(new SavedMapList(map, entry.Many<uint>(field.Offset + at, (int)size).ToArray()));
            at += (int)size * 4;
        }
        return result;

        uint Next()
        {
            if (field.Length - at < 4)
                throw Damaged(field, at);

            at += 4;
            return entry.Read<uint>(field.Offset + at - 4);
        }
    }

    /// <summary>A header, then a block for each map: "CSBC", map ID, size, two packed counts, entries, zeros up to a multiple of 16</summary>
    List<SavedMapBlock<SavedCharacterState>> ReadCharacterStates() => ReadBlocks<SavedCharacterState>(characters, 0x20524843, 0x10, header =>
    {
        if (!entry.Data.Slice(header, 4).SequenceEqual("CSBC"u8))
            return null;

        uint counts = entry.Read<uint>(header + 0xC);
        return (entry.Read<uint>(header + 4), entry.Read<int>(header + 8), (int)(counts & 0x3FFF), (int)(counts >> 14 & 0x3FFF));
    });

    /// <summary>A header, then a block for each map: map ID, size, two counts, entries</summary>
    List<SavedMapBlock<T>> ReadAssets<T>(SavedRange range, uint magic) where T : unmanaged => ReadBlocks<T>(range, magic, 8, header =>
        (entry.Read<uint>(header), entry.Read<int>(header + 4), entry.Read<int>(header + 8), entry.Read<int>(header + 0xC)));

    /// <param name="range">The whole part</param>
    /// <param name="magic">Its first four bytes</param>
    /// <param name="start">Size of the header of the whole part</param>
    /// <param name="readHeader">Map ID, size of the block with its header, number of entries and total, for the offset of a block; null if it is none</param>
    unsafe List<SavedMapBlock<T>> ReadBlocks<T>(SavedRange range, uint magic, int start, Func<int, (uint Map, int Size, int Count, int Total)?> readHeader)
        where T : unmanaged
    {
        const int HeaderSize = 0x10;
        const uint End = 0xFFFFFFFF;
        var result = new List<SavedMapBlock<T>>();
        if (range.Length == 0)
            return result;

        if (range.Length < start || entry.Read<uint>(range.Offset) != magic)
            throw Damaged(range, 0);

        int at = start;
        while (range.Length - at >= HeaderSize)
        {
            if (readHeader(range.Offset + at) is not { } block)
                break;
            if (block.Map == End)
                return result;
            if (block.Size < HeaderSize || block.Size > range.Length - at || block.Count < 0 || (long)block.Count * sizeof(T) > block.Size - HeaderSize)
                break;

            result.Add(new SavedMapBlock<T>(entry, block.Map, block.Total, range.Offset + at + HeaderSize, block.Count));
            at += block.Size;
        }
        throw Damaged(range, at);
    }

    InvalidDataException Damaged(SavedRange range, int at) =>
        new($"{entry.Name} has world state that can't be read at 0x{range.Offset + at:X}: it is damaged, or from an unknown version.");
}
