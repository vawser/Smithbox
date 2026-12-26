using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrHoverWarpCtrl. Moves a character to a given place and rotation over a short time, for example to an object it uses</summary>
[GameClass("NS_SPRJ::CSChrHoverWarpCtrl", Vtable = 0x2A8F850, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSChrHoverWarpCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Control the warp belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor BE6560")]
    public ChrCtrl* ChrCtrl;

    /// <summary>Position the character ends at. With MoveType 0 it is the distance that is left to move.</summary>
    [FieldOffset(0x20)]
    [Source("BE6690 takes it from the warp's settings; BE6EF0 moves the character towards it; BE6750 takes the step off it when MoveType is 0")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character ends with (radians). With MoveType 0 it is the turn that is left.</summary>
    [FieldOffset(0x30)]
    [Source("BE6690 takes it from the warp's settings; BE6A50 turns the character towards it; BE6750 takes the step off it when MoveType is 0")]
    public Vector4 TargetAngles;

    /// <summary>Seconds until the position is reached.</summary>
    [FieldOffset(0x40)]
    [Source("BE6750 lowers it by the frame time; BE69D0")]
    public float MoveTimeLeft;

    /// <summary>Seconds until the rotation is reached.</summary>
    [FieldOffset(0x44)]
    [Source("BE6750 lowers it by the frame time; BE6950")]
    public float TurnTimeLeft;

    /// <summary>Length of the move in seconds.</summary>
    [FieldOffset(0x48)]
    [Source("BE6690 stores the same value as MoveTimeLeft; BE6EF0 divides by it")]
    public float MoveDuration;

    /// <summary>Length of the turn in seconds.</summary>
    [FieldOffset(0x4C)]
    [Source("BE6690 stores the same value as TurnTimeLeft; BE6950 divides by it")]
    public float TurnDuration;

    /// <summary>0 moves by a distance, 1 sets the position on the way to the target in each update, 2 moves there through the physics.</summary>
    [FieldOffset(0x50)]
    [Source("BE6690 takes it from the warp's settings; BE6EF0 and BE6A50 switch on it; 2 when created")]
    public int MoveType;

    /// <summary>The character is being moved to the target.</summary>
    [FieldOffset(0x54)]
    [Source("BE6750 sets it while MoveTimeLeft or TurnTimeLeft is above 0")]
    public bool IsWarping;
}
