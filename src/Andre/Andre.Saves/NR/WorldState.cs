namespace Andre.Saves.NR;

partial class CharacterSlot
{
    WorldStateReader World => new(entry);

    IReadOnlyList<SavedMapBlock<SavedCharacterState>>? characterStates;
    IReadOnlyList<SavedMapBlock<SavedAssetState>>? assetStates;
    IReadOnlyList<SavedChunk>? networkParts;

    /// <summary>Characters whose state is kept, by map: mostly the dead ones</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedCharacterState>> CharacterStates => characterStates ??= World.Characters(characters);

    /// <summary>Broken assets and those whose item was picked up, by map</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedMapBlock<SavedAssetState>> AssetStates => assetStates ??= World.Assets<SavedAssetState>(assets, WorldStateReader.AssetMagic);

    /// <summary>Decals around the character, with positions relative to <see cref="DecalMapId"/></summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedDecal> Decals => World.Decals(stage, 8);

    /// <summary>Packed ID of the map the positions of <see cref="Decals"/> are relative to; null when there is nothing about decals</summary>
    public uint? DecalMapId => stage.Length < 8 ? null : entry.Read<uint>(stage.Offset + 4);

    /// <summary>The parts of the network data. They aren't taken apart, and can hold data of other players.</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedChunk> NetworkParts => networkParts ??= SavedChunk.Read(entry, network);
}
