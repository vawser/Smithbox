using System.Runtime.InteropServices;

namespace Andre.Saves.AC6;

/// <summary>Start of a character's save.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC4)]
public struct SlotHeader
{
    /// <summary>Version of the save's structure, not of the game</summary>
    [FieldOffset(0x0)]
    public int Version;

    /// <summary>Packed ID of the map or, without one, the ID of the story mission</summary>
    [FieldOffset(0x4)]
    public int MapId;

    /// <summary>Play time in seconds</summary>
    [FieldOffset(0x8)]
    public int PlayTime;
}

/// <summary>An inventory entry.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct InventoryEntry
{
    /// <summary>Handle of the item, -1 for an empty entry. The equipment slots refer to a part by it.</summary>
    public uint Handle;

    /// <summary>Item ID with the category in its top four bits, -1 for an empty entry</summary>
    public uint ItemId;
    public uint Quantity;

    /// <summary>Number that rises with every item picked up</summary>
    public uint AcquireNumber;

    public readonly bool IsEmpty => Handle == uint.MaxValue;
}

/// <summary>A part the shop and the garage can offer.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public struct SavedShopPart
{
    /// <summary>Item ID with the category in its top four bits</summary>
    [FieldOffset(0x0)]
    public uint ItemId;

    /// <summary>1 when the game noted the part as received. Parts the player owns count as received without it.</summary>
    [FieldOffset(0x4)]
    public byte IsObtained;
}

/// <summary>Best rank of a mission.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedMissionRank
{
    public int MissionId;

    /// <summary>4 S, 3 A, 2 B, 1 C, 0 D, -2 not finished</summary>
    public sbyte Rank;
}

/// <summary>State of something the player can receive once.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedReceipt
{
    /// <summary>Param row it is about</summary>
    public int Id;

    /// <summary>0 not received, 1 received in the running mission, 2 kept</summary>
    public byte State;
}

/// <summary>Progress in a mission.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedMissionFlag
{
    /// <summary>What the game keeps for the mission; the values haven't been traced. 1 and 0x11 are common.</summary>
    public int Value;

    /// <summary>The mission, 0 for an empty place</summary>
    public int MissionId;
}

/// <summary>Where the game goes on, and penalties for lost connections.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B)]
public unsafe struct SavedProgress
{
    /// <summary>The player starts the next map completely restored</summary>
    [FieldOffset(0x0)]
    public byte IsPlayerResetRequested;

    /// <summary>ID of the point the map was last started at</summary>
    [FieldOffset(0x5)]
    public fixed byte StartPoint[12];

    /// <summary>Packed ID of the map with <see cref="StartPoint"/>, -1 for none</summary>
    [FieldOffset(0x11)]
    public int StartMapId;

    /// <summary>Point the player starts at within the map, all zero and -1 for none</summary>
    [FieldOffset(0x1A)]
    public fixed byte RespawnPoint[12];

    /// <summary>The save was written in a multiplayer session. The game adds a penalty when it loads such a save.</summary>
    [FieldOffset(0x26)]
    public byte IsInOnlineSession;

    /// <summary>Points for lost connections, 0 to 2000</summary>
    [FieldOffset(0x27)]
    public int DisconnectPoints;
}

/// <summary>A date and time.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedDate
{
    /// <summary>In units of 100 nanoseconds since the year 1601, in UTC</summary>
    public long FileTime;

    /// <summary>The same date, packed by the game</summary>
    public ulong Packed;

    /// <summary>The date, or null when it isn't valid</summary>
    public readonly DateTime? Utc => FileTime > 0 && FileTime <= DateTime.MaxValue.ToFileTimeUtc() ? DateTime.FromFileTimeUtc(FileTime) : null;
}

/// <summary>The settings menu.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public struct SavedOptions
{
    /// <summary>How fast the camera turns, 0 to 10</summary>
    [FieldOffset(0x0)]
    public byte CameraSpeed;

    /// <summary>Strength of the controller vibration, 0 to 10</summary>
    [FieldOffset(0x1)]
    public byte Rumble;

    /// <summary>Brightness, 0 to 10</summary>
    [FieldOffset(0x2)]
    public byte Brightness;

    /// <summary>Kind of sound output, 0 to 2</summary>
    [FieldOffset(0x3)]
    public byte SoundType;

    /// <summary>Volume of everything, 0 to 10</summary>
    [FieldOffset(0x4)]
    public byte MasterVolume;

    /// <summary>Volume of the music, 0 to 10</summary>
    [FieldOffset(0x5)]
    public byte MusicVolume;

    /// <summary>Volume of the sound effects, 0 to 10</summary>
    [FieldOffset(0x6)]
    public byte EffectVolume;

    /// <summary>Volume of the voices, 0 to 10</summary>
    [FieldOffset(0x7)]
    public byte VoiceVolume;

    /// <summary>Blood setting of older games, 0 to 2</summary>
    [FieldOffset(0x8)]
    public byte Blood;

    /// <summary>Shows subtitles</summary>
    [FieldOffset(0x9)]
    public bool IsSubtitleEnabled;

    /// <summary>How the HUD is shown</summary>
    [FieldOffset(0xA)]
    public byte HudDisplay;

    /// <summary>Setting for turning the camera left and right</summary>
    [FieldOffset(0xB)]
    public bool IsCameraXInverted;

    /// <summary>Setting for turning the camera up and down</summary>
    [FieldOffset(0xC)]
    public bool IsCameraYInverted;

    /// <summary>Uses the left stick button for jumping</summary>
    [FieldOffset(0x10)]
    public bool IsJumpButtonL3;

    /// <summary>The camera reset also levels the view up and down</summary>
    [FieldOffset(0x11)]
    public bool IsCameraResetUpDown;

    /// <summary>Setting for the direction of the camera</summary>
    [FieldOffset(0x12)]
    public byte CameraDirection;

    /// <summary>Voice chat is turned on</summary>
    [FieldOffset(0x15)]
    public bool IsVoiceChatEnabled;

    /// <summary>The picture is shown in HDR, when the display supports it</summary>
    [FieldOffset(0x16)]
    public bool IsHdrEnabled;

    /// <summary>Choice between picture quality and frame rate on consoles</summary>
    [FieldOffset(0x1A)]
    public byte PerformanceMode;

    /// <summary>How the camera of the map menu moves, 0 or 1 in the lowest two bits</summary>
    [FieldOffset(0x3A)]
    public byte MapCameraMode;

    /// <summary>How boosting is controlled, 0 to 3</summary>
    [FieldOffset(0x3B)]
    public byte BoostControl;

    /// <summary>Drops empty weapons without asking</summary>
    [FieldOffset(0x43)]
    public bool IsAutoPurgeEnabled;

    /// <summary>How the limiter release is triggered: 1 holds two buttons, 0 is the other way</summary>
    [FieldOffset(0x44)]
    public byte LimiterReleaseControl;
}

/// <summary>Equipment slots with a known use; the game has 52 in all.</summary>
public enum EquipSlot
{
    LeftArmWeapon = 0,
    RightArmWeapon = 1,
    LeftBackWeapon = 2,
    RightBackWeapon = 3,
    Expansion = 11,
    Head = 18,
    Core = 19,
    Arms = 20,
    Legs = 21,
    Booster = 23,
    Generator = 24,
    Fcs = 25,
}
