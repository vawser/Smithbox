using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>Start of a character slot.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SlotHeader
{
    /// <summary>Version of the slot's structure, not of the game; 0 for a slot that was never used</summary>
    public int Version;

    /// <summary>Packed ID of the map the character is in: area, block, region and index, from the highest byte down</summary>
    public uint MapId;

    /// <summary>Play time in milliseconds</summary>
    public uint PlayTime;

    public int Unk_C;
}

/// <summary>An effect kept over loading.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0x10)]
public struct SavedSpEffect
{
    /// <summary>SpEffectParam row, -1 for none</summary>
    public int Id;

    /// <summary>Share of its time that is left, 1 for effects that don't end</summary>
    public float RemainingTime;

    public int Unk_8;
    public int Unk_C;
}

/// <summary>Which of the equipped weapons and ammunition is in use.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ActiveEquipment
{
    /// <summary>1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands</summary>
    public int ArmStyle;

    /// <summary>Left weapon in use, 0 to 2</summary>
    public int LeftWeaponSlot;

    /// <summary>Right weapon in use, 0 to 2</summary>
    public int RightWeaponSlot;
    public int ArrowSlot1;
    public int ArrowSlot2;
    public int BoltSlot1;
    public int BoltSlot2;
}

/// <summary>A stack of items in the inventory or the storage box.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct InventoryEntry
{
    /// <summary>Handle of the item, 0 for an empty entry. See <see cref="CharacterSlot.ItemIdOf"/>.</summary>
    public uint Handle;
    public int Quantity;

    /// <summary>The lowest bit is a flag of the entry, the others a number that rises with each item picked up</summary>
    public uint AcquireNumberAndFlag;

    /// <summary>Order of picking up, for sorting</summary>
    public readonly uint AcquireNumber => AcquireNumberAndFlag >> 1;
}

/// <summary>An item in a quick item or pouch slot.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ItemSlot
{
    /// <summary>Handle of the item, 0 for an empty slot</summary>
    public uint Handle;

    /// <summary>Inventory entry of the item, -1 for none</summary>
    public int InventoryIndex;
}

/// <summary>A memorised spell.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SpellSlot
{
    /// <summary>MagicParam row, -1 for an empty slot</summary>
    public int MagicId;
    public int Unk_4;
}

/// <summary>Whether an item is refilled from the storage box.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 8)]
public struct AutoReplenishSetting
{
    /// <summary>Item ID with its category in the top four bits</summary>
    public uint ItemId;
    public bool IsOn;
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

    /// <summary>Position to go back to in the player's own world</summary>
    public Vector3 ReturnPosition;
    public Vector4 ReturnRotation;
}

/// <summary>Where the character comes back.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedRespawn
{
    /// <summary>The next spawn uses a point entity instead of a start point</summary>
    public bool IsWarpToPoint;

    /// <summary><see cref="RespawnPointEntityId"/> names a point that exists</summary>
    public bool HasRespawnPoint;

    /// <summary>Entity ID of the point the character respawns at</summary>
    public int RespawnPointEntityId;

    /// <summary>Entity ID of the point for the next spawn only, 0 for none</summary>
    public int WarpPointEntityId;

    /// <summary>Entity ID of the start point to spawn at, 0 for none</summary>
    public int StartPointEntityId;
    public byte Unk_E;
}

/// <summary>Progress that isn't part of the player data.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedProgress
{
    /// <summary>All status ailments are cured at the next spawn</summary>
    public bool IsStatusCureRequested;

    /// <summary>The character is healed fully at the next spawn</summary>
    public bool IsFullHealRequested;
    public bool IsBigRuneEnchantPending;
    public int DeathCount;

    /// <summary>Character type to restore at the next map load, -1 for none</summary>
    public int SavedCharacterType;
    public byte Unk_B;
    public int Unk_C;

    /// <summary>Entity ID of the grace that was last rested at or warped to</summary>
    public int LastGraceEntityId;

    /// <summary>The character was in a multiplayer session</summary>
    public bool IsInOnlineSession;

    /// <summary>Points for leaving multiplayer without ending the session</summary>
    public int DisconnectPenalty;

    /// <summary>Random slot that decides which random enemies appear</summary>
    public int RandomAppearSlot;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedWeather
{
    /// <summary>Map area number the weather was chosen for</summary>
    public short AreaNo;

    /// <summary>Weather type, -1 for none</summary>
    public short Weather;

    /// <summary>In-game seconds the weather has left</summary>
    public int Lifespan;
    public int Unk_8;
}

/// <summary>Time of day in the game world.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedTime
{
    public int Hour;
    public int Minute;
    public int Second;
}

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0x10)]
public struct SavedGameVersion
{
    /// <summary>Version of the game the character was created with</summary>
    public int Created;

    /// <summary>Version of the game that last wrote the slot, up to the first load by a different version</summary>
    public int Saved;

    /// <summary>The character has only been played with one version of the game</summary>
    public bool IsSingleVersion;
}
