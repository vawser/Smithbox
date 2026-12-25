using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPairAnimNode. One character's half of a throw or a ride</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x2C19CC8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSPairAnimNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character this half belongs to</summary>
    [FieldOffset(0x10)]
    [Source("getter 4FCB00 returns it and the ride code reads its modules")]
    public ChrIns* Owner;

    /// <summary>Handle of the other character of the pair</summary>
    [FieldOffset(0x18)]
    [Source("getter 4FCB40 looks the character with this handle up")]
    public ulong PartnerHandle;

    /// <summary>Position the character is brought to for the shared animation</summary>
    [FieldOffset(0x20)]
    [Source("function 484570 compares it with the character's position, 494BF0 hands it over with TargetRotation")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character is brought to for the shared animation, in radians</summary>
    [FieldOffset(0x30)]
    [Source("function 484570 compares its y with the character's facing")]
    public Vector4 TargetRotation;

    /// <summary>This character is part of a pair now</summary>
    [FieldOffset(0x40)]
    [Source("function 4FBB40 sets it in both halves through 4FCE10; 4FC9F0 leaves the pair when it is set and clears it")]
    public bool IsPaired;

    /// <summary>The character is where the shared animation needs it</summary>
    [FieldOffset(0x41)]
    [Source("4FCCE0 sets it once the virtual check for the place succeeds; 4FBB40 sets it at once (4FCDF0) for the half that needs no move")]
    public bool IsInPlace;

    /// <summary>The character is still being brought to TargetPosition</summary>
    [FieldOffset(0x42)]
    [Source("4FBB40 and 4FBEA0 set it through 4FCDE0 for the half that has to move; 4FCCE0 clears it when the character is in place")]
    public bool IsMovingIntoPlace;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x43)]
    public byte Unk_43;

    /// <summary>Heights and angles are left out of the check whether the pair may start</summary>
    [FieldOffset(0x44)]
    [Source("484860 checks nothing but RideParam.dist when it is set; 4FBB40 gives the pair three times PairTimeout")]
    public bool IsOnlyDistanceChecked;
}
