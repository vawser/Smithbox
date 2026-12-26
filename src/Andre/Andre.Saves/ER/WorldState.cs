using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>A list of maps kept for one map. What the game uses it for isn't known.</summary>
/// <param name="MapId">Packed ID of the map the list is for</param>
/// <param name="MapIds">Packed IDs of the maps in it</param>
public sealed record SavedMapList(uint MapId, uint[] MapIds);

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

partial class CharacterSlot
{
    WorldStateReader World => new(entry);

    IReadOnlyList<SavedMapList>? mapLists;
    IReadOnlyList<SavedMapBlock<SavedCharacterState>>? characterStates;
    IReadOnlyList<SavedMapBlock<SavedAssetState>>? assetStates;
    IReadOnlyList<SavedMapBlock<SavedPickedAsset>>? pickedAssets;

    /// <summary>Lists of maps, mostly empty. A copy: changes to it aren't saved.</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapList> MapLists => mapLists ??= ReadMapLists();

    /// <summary>Characters whose state is kept, by map: mostly the dead ones</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedCharacterState>> CharacterStates => characterStates ??= World.Characters(characters);

    /// <summary>Broken assets and those whose item was picked up, by map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedAssetState>> AssetStates => assetStates ??= World.Assets<SavedAssetState>(assets, WorldStateReader.AssetMagic);

    /// <summary>Assets whose item was picked up at some time, by map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedPickedAsset>> PickedAssets => pickedAssets ??= World.Assets<SavedPickedAsset>(pickedAssetRange, WorldStateReader.PickedAssetMagic);

    /// <summary>Decals around the character, with positions relative to a map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedDecal> Decals => World.Decals(stage, 4);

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
                throw World.Damaged(field, at);

            result.Add(new SavedMapList(map, entry.Many<uint>(field.Offset + at, (int)size).ToArray()));
            at += (int)size * 4;
        }
        return result;

        uint Next()
        {
            if (field.Length - at < 4)
                throw World.Damaged(field, at);

            at += 4;
            return entry.Read<uint>(field.Offset + at - 4);
        }
    }
}
