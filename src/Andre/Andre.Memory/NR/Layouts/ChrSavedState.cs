using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x20. It has no vtable, so the game doesn't tell its name. inferred: event animation, ragdoll state, position and ride state kept for when the character loads again.</summary>
[GameClass("CS::ChrIns+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct ChrSavedState
{
    /// <summary>Animation forced by an event.</summary>
    [FieldOffset(0x0)]
    [Source("42A0B0, 42A5E0 and 42A570 write it together with the event module")]
    public int EventAnimId;

    /// <summary>Saved state of each ragdoll body, RagdollBodyCount entries.</summary>
    [FieldOffset(0x8)]
    [Source("DB4240 allocates it and copies the state of each body into it")]
    public nint RagdollBodyStates;

    /// <summary>Number of ragdoll bodies with a saved state; 0 none.</summary>
    [FieldOffset(0x10)]
    [Source("same use as in ER, function 383A00")]
    public int RagdollBodyCount;

    /// <summary>Motion mode the ragdoll is restored with.</summary>
    [FieldOffset(0x18)]
    [Source("same use as in ER, function 383A00")]
    public byte RagdollMotionMode;

    [FieldOffset(0x40)]
    [Source("moved with the world origin")]
    public Vector4 Position;

    [FieldOffset(0x50)]
    [Source("inferred: stored next to the position")]
    public Vector4 Rotation;

    [FieldOffset(0x70)]
    [Source("same use as in ER, function 383A00")]
    public int PatrolBehaviorId;

    /// <summary>Ride state to restore: 0 none, 5 as rider, 6 as mount.</summary>
    [FieldOffset(0x80)]
    [Source("4815A0 and 667650")]
    public int RideRestoreType;

    /// <summary>Handle of the rider or mount to restore.</summary>
    [FieldOffset(0x88)]
    [Source("4815A0 and 667650")]
    public ulong RidePartnerHandle;
}
