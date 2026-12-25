using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetAIManipulator. Moves a character that another player's game controls, from the states it sends.</summary>
[GameClass("CS::NetAIManipulator", Vtable = 0x2A2F868, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct NetAIManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0xC0)]
    [Source("3D4540 takes it from the received state")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians.</summary>
    [FieldOffset(0xD0)]
    [Source("3D4540 takes it from the received state")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0xE0)]
    [Source("3D4730: way left divided by the time between states; 3D3B10 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0xF0)]
    [Source("3D3B10 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    [FieldOffset(0x100)]
    [Source("3D4730 sets it when the needed speed is too high; 3D3B10 then moves the whole way at once")]
    public bool SnapToPosition;

    [FieldOffset(0x101)]
    [Source("3D3B10 then turns the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x104)]
    [Source("counted up by the frame time, 0 when a state arrives")]
    public float TimeSinceState;

    /// <summary>What the character is aiming at: 0 nothing, 1 a character, 2 a position.</summary>
    [FieldOffset(0x1B0)]
    [Source("copied from the received state; 3D3250 uses TargetHandle for 1, 3D3B10 fills AimPosition for 2")]
    public byte TargetType;

    /// <summary>Position it aims at when TargetType is 2.</summary>
    [FieldOffset(0x1C0)]
    [Source("written when TargetType is 2")]
    public Vector4 AimPosition;

    /// <summary>Handle of the character it aims at when TargetType is 1.</summary>
    [FieldOffset(0x1D0)]
    [Source("3D3250 finds the character with it")]
    public long TargetHandle;

    /// <summary>Which point of the target character it aims at, below 0 for its position.</summary>
    [FieldOffset(0x1D8)]
    [Source("3D3250 takes that point of the target character")]
    public int TargetPointIndex;

    /// <summary>The position that was sent is relative to the asset the character stands on.</summary>
    [FieldOffset(0x1DC)]
    [Source("3D4540 sets it when the character stands on the asset that was sent and turns the position from asset space into world space")]
    public bool IsPositionOnAsset;

    [FieldOffset(0x1DD)]
    [Source("set for each received state, virtual 170 clears it")]
    public bool HasNewState;

    /// <summary>Not named yet. Seen: returned by 3D3550 virtual CS::NetAIManipulator[178]; set to 0.</summary>
    [FieldOffset(0x1DE)]
    public byte Unk_1DE;
}
