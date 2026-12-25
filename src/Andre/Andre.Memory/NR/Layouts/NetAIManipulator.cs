using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetAIManipulator. Moves a character that another player's game controls, from the states it sends.</summary>
[GameClass("CS::NetAIManipulator", Vtable = 0x2C0A0E0, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct NetAIManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0xC0)]
    [Source("3AF8D0 takes it from the received state")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians.</summary>
    [FieldOffset(0xD0)]
    [Source("3AF8D0 takes it from the received state")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0xE0)]
    [Source("same use as in ER, function 3ACCE0")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0xF0)]
    [Source("same use as in ER, function 3ACCE0")]
    public Vector4 TurnVelocity;

    [FieldOffset(0x100)]
    [Source("same use as in ER, function 3ACCE0")]
    public bool SnapToPosition;

    [FieldOffset(0x101)]
    [Source("3AFAC0 sets it; 3ADF50 then turns the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x104)]
    [Source("counted up by the frame time, 0 when a state arrives")]
    public float TimeSinceState;

    [FieldOffset(0x108)]
    [Source("vector allocator, constructor 3ACCE0")]
    public nint TargetsAllocator;

    /// <summary>Targets for the character's attacks, 0x50 bytes each.</summary>
    [FieldOffset(0x110)]
    [Source("3AD670 hands copies out, 3AD980 copies the list of another manipulator")]
    public nint TargetsBegin;

    [FieldOffset(0x118)]
    [Source("3AD980 raises it by 0x50 for each target")]
    public nint TargetsEnd;

    [FieldOffset(0x120)]
    [Source("3AD980 compares TargetsEnd with it before it adds a target")]
    public nint TargetsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as rdx to 33C630; set to 0.</summary>
    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Not named yet. Seen: passed as r8 to 33C630; set to 0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>What the character is aiming at: 0 nothing, 1 a character, 2 a position.</summary>
    [FieldOffset(0x1A0)]
    [Source("same use as in ER, function 3ACCE0")]
    public byte TargetType;

    /// <summary>Position it aims at when TargetType is 2.</summary>
    [FieldOffset(0x1B0)]
    [Source("written when TargetType is 2")]
    public Vector4 AimPosition;

    /// <summary>Handle of the character it aims at when TargetType is 1.</summary>
    [FieldOffset(0x1C0)]
    [Source("3AD460 finds the character with it")]
    public long TargetHandle;

    /// <summary>Which point of the target character it aims at, below 0 for its position.</summary>
    [FieldOffset(0x1C8)]
    [Source("3AD460 takes that point of the target character")]
    public int TargetPointIndex;

    /// <summary>The position that was sent is relative to the asset the character stands on.</summary>
    [FieldOffset(0x1CC)]
    [Source("3AF8D0 sets it when the character stands on the asset that was sent and turns the position from asset space into world space")]
    public bool IsPositionOnAsset;

    [FieldOffset(0x1CD)]
    [Source("3ADF50 sets it for a received state, virtual [188] clears it")]
    public bool HasNewState;

    /// <summary>Not named yet. Seen: returned by 3AD880 virtual CS::NetAIManipulator[190]; set to 0.</summary>
    [FieldOffset(0x1CE)]
    public byte Unk_1CE;
}
