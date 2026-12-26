using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>Start of a character slot.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SlotHeader
{
    /// <summary>Version of the slot's structure, not of the game</summary>
    public int Version;

    /// <summary>Packed ID of the map the character is in: area, block, region and index, from the highest byte down</summary>
    public uint MapId;
    public int Unk_8;
    public int Unk_C;
}

/// <summary>An effect kept over loading.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedSpEffect
{
    /// <summary>SpEffectParam row, -1 for none</summary>
    public int Id;

    /// <summary>Share of its time that is left</summary>
    public float RemainingTime;
}

/// <summary>A stack of items in the inventory.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct InventoryEntry
{
    /// <summary>Handle of the item, 0 for an empty entry. See <see cref="CharacterSlot.ItemIdOf"/>.</summary>
    public uint Handle;
    public int Quantity;

    /// <summary>Rises with each item picked up, for sorting</summary>
    public int AcquireNumber;
    public byte Unk_C;
    public byte Unk_D;
}

/// <summary>The runes the character has lost, and where.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public struct SavedLostRunes
{
    [FieldOffset(0x0)]
    public Vector3 Position;

    /// <summary>In radians; Y is the direction</summary>
    [FieldOffset(0xC)]
    public Vector3 Rotation;

    /// <summary>Packed ID of the map, -1 for none</summary>
    [FieldOffset(0x18)]
    public uint MapId;

    /// <summary>Lost runes, -1 when there are none to find</summary>
    [FieldOffset(0x1C)]
    public int Runes;

    [FieldOffset(0x20)]
    public int Unk_20;

    [FieldOffset(0x24)]
    public int Unk_24;

    [FieldOffset(0x28)]
    public byte Unk_28;

    /// <summary>There are lost runes</summary>
    [FieldOffset(0x29)]
    public bool Exists;
}

/// <summary>Where the character stands.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedPlace
{
    /// <summary>Position the character is loaded at, relative to the map in <see cref="MapId"/></summary>
    public Vector3 Position;
    public uint MapId;

    /// <summary>Rotation in radians; Y is the direction the character faces</summary>
    public Vector4 Rotation;

    /// <summary>The position can be used</summary>
    public bool HasPosition;

    /// <summary>Map to go back to in the player's own world, -1 for none</summary>
    public uint ReturnMapId;
    public Vector3 ReturnPosition;
    public Vector4 ReturnRotation;
}

/// <summary>Where the character comes back.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedRespawn
{
    /// <summary>The next spawn uses a point entity instead of a start point</summary>
    public bool IsWarpToPoint;
    public byte Unk_1;

    /// <summary>Entity ID of the point the character respawns at</summary>
    public int RespawnPointEntityId;

    /// <summary>Entity ID of the point for the next spawn only, 0 for none</summary>
    public int WarpPointEntityId;
}

/// <summary>Progress that isn't part of the player data.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedProgress
{
    /// <summary>All status ailments are cured at the next spawn</summary>
    public bool IsStatusCureRequested;
    public byte Unk_1;
    public uint DeathCount;

    /// <summary>Character type to restore at the next map load, -1 for none</summary>
    public int SavedCharacterType;
    public byte Unk_A;
    public int Unk_B;

    /// <summary>Random slot that decides which random enemies appear</summary>
    public int RandomAppearSlot;
    public byte GameMode;

    /// <summary>Kind of expedition</summary>
    public byte PlayMode;
    public byte MultiplayState;
    public byte PlayPhase;

    /// <summary>Nightlord of the expedition, as a NightBossMenuParam row; 0xFF for none</summary>
    public byte TargetBoss;
    public ushort ScenarioSection;

    /// <summary>The expedition is against the Everdark Sovereign version</summary>
    public bool IsEverdarkSovereign;
}
