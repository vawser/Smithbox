using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::GameDataMan points to at 0x38. It has no vtable, so the game doesn't tell its name. Where the player died and what was lost there.</summary>
[GameClass("NS_SPRJ::GameDataMan+38", Size = 0x44)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct BloodstainInfo
{
    /// <summary>Position of the stain.</summary>
    [FieldOffset(0x0)]
    [Source("6D7570 stores UsablePosition of the replay recorder in the own world and GameMan ReturnPosition in another one; 6D73B0 moves it along when an event moves the area it lies in")]
    public Vector3 Position;

    /// <summary>Direction the character faced.</summary>
    [FieldOffset(0xC)]
    [Source("6D7570 stores UsableRotation of the replay recorder in the own world and GameMan ReturnRotation in another one")]
    public Vector3 Angles;

    /// <summary>Position where the player died.</summary>
    [FieldOffset(0x18)]
    [Source("6D7570 stores the character's position (9F0870)")]
    public Vector3 DeathPosition;

    /// <summary>Direction the character faced at death.</summary>
    [FieldOffset(0x24)]
    [Source("6D7570 stores the character's angles (9EEC10)")]
    public Vector3 DeathAngles;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0x30)]
    [Source("6D7570 and 7B1600 only store -1")]
    public int UnusedValue;

    /// <summary>Humanity lost.</summary>
    [FieldOffset(0x34)]
    [Source("6D7570 stores PlayerGameData Humanity")]
    public int Humanity;

    /// <summary>Sen lost; -1 for none.</summary>
    [FieldOffset(0x38)]
    [Source("6D7570 stores the sen the player had")]
    public int Sen;

    /// <summary>Packed ID of the map of the stain, -1 for none.</summary>
    [FieldOffset(0x3C)]
    [Source("6D7570 stores UsableMapId of the replay recorder in the own world and GameMan ReturnMapId in another one (831BD0)")]
    public int MapId;

    /// <summary>The player was not in their own world.</summary>
    [FieldOffset(0x40)]
    [Source("6D7570 sets it when the character type 9F37D0 is not 0")]
    public bool IsPhantom;
}
