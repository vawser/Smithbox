using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x18. It has no vtable, so the game doesn't tell its name. inferred: event animation, ragdoll state, position and ride state kept for when the character loads again.</summary>
[GameClass("CS::ChrIns+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct ChrSavedState
{
    /// <summary>Animation forced by an event.</summary>
    [FieldOffset(0x0)]
    [Source("43AB20, 43B020 and 43AFB0 write it together with the event module")]
    public int EventAnimId;

    /// <summary>Saved state of each ragdoll body; RagdollBodyCount says how many.</summary>
    [FieldOffset(0x8)]
    [Source("C7A790 allocates it and copies the state of each body into it; C7BDC0 gives them back, 3C0100 frees it")]
    public nint RagdollBodyStates;

    /// <summary>Number of ragdoll bodies with a saved state; 0 none.</summary>
    [FieldOffset(0x10)]
    [Source("C7A790 stores the number of bodies whose states it copied to the array at 8; C7BDC0 uses it")]
    public int RagdollBodyCount;

    /// <summary>Motion mode the ragdoll is restored with.</summary>
    [FieldOffset(0x18)]
    [Source("C7A790 stores the motion mode of the ragdoll (3 as 2) when it is removed; C7BDC0 gives it to the new one")]
    public byte RagdollMotionMode;

    [FieldOffset(0x40)]
    [Source("moved with the world origin")]
    public Vector4 Position;

    [FieldOffset(0x50)]
    [Source("inferred: stored next to the position")]
    public Vector4 Rotation;

    [FieldOffset(0x70)]
    [Source("EMEVD 2004[49] Change Character Patrol Behavior writes it (3F7720)")]
    public int PatrolBehaviorId;

    /// <summary>Ride state to restore: 0 none, 5 as rider, 6 as mount.</summary>
    [FieldOffset(0x84)]
    [Source("4752F0 and 651EF0")]
    public int RideRestoreType;

    /// <summary>Handle of the rider or mount to restore.</summary>
    [FieldOffset(0x88)]
    [Source("4752F0 and 651EF0")]
    public ulong RidePartnerHandle;
}
