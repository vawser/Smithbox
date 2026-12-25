using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NetAIManipulator. Moves a character that another player's game controls, from the states it sends.</summary>
[GameClass("CS::NetAIManipulator", Vtable = 0x37DCB98, Size = 0x3F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F0)]
public unsafe struct NetAIManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +2328 (UInt64); address passed as rcx to 9575B0; passed as rcx to 51C5E0.</summary>
    [FieldOffset(0x1A0)]
    public uint Unk_1A0;

    [FieldOffset(0x1A4)]
    public uint Unk_1A4;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0x1B0)]
    [Source("71BFB0 takes it from the received state")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians.</summary>
    [FieldOffset(0x1C0)]
    [Source("71BFB0 takes it from the received state")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0x1D0)]
    [Source("71C1C0: way left divided by the time between states; 71B2F0 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0x1E0)]
    [Source("71B2F0 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    [FieldOffset(0x1F0)]
    [Source("71C1C0 sets it when the needed speed is too high; 71B2F0 then moves the whole way at once")]
    public bool SnapToPosition;

    [FieldOffset(0x1F1)]
    [Source("71B2F0 then turns the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x1F4)]
    [Source("counted up by the frame time, 0 when a state arrives")]
    public float TimeSinceState;

    /// <summary>Not named yet. Seen: copied to CS::ChrIns+4174; copied to another object; set to 0.</summary>
    [FieldOffset(0x1F8)]
    public byte Unk_1F8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1F9)]
    public byte Unk_1F9;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1FA)]
    public byte Unk_1FA;

    /// <summary>What the character is aiming at: 0 nothing, 1 a character, 2 a position.</summary>
    [FieldOffset(0x3C0)]
    [Source("copied from the received state; 71ABF0 uses TargetHandle for 1, 71B2F0 fills AimPosition for 2")]
    public byte TargetType;

    /// <summary>Position it aims at when TargetType is 2.</summary>
    [FieldOffset(0x3D0)]
    [Source("written when TargetType is 2")]
    public Vector4 AimPosition;

    /// <summary>Handle of the character it aims at when TargetType is 1.</summary>
    [FieldOffset(0x3E0)]
    [Source("71ABF0 finds the character with it")]
    public long TargetHandle;
}
