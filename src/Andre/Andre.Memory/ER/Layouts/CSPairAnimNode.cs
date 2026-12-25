using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPairAnimNode. One character's half of a throw or a ride</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x2A4DBF0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSPairAnimNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character this half belongs to</summary>
    [FieldOffset(0x10)]
    [Source("getter 4F0A20 returns it and the ride code reads its modules")]
    public ChrIns* Owner;

    /// <summary>Handle of the other character of the pair</summary>
    [FieldOffset(0x18)]
    [Source("getter 4F0A60 looks the character with this handle up")]
    public ulong PartnerHandle;

    /// <summary>Position the character is brought to for the shared animation</summary>
    [FieldOffset(0x20)]
    [Source("479AF0 measures the character's distance to it, 4841A0 fills it and moves the character there")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character is brought to for the shared animation, in radians</summary>
    [FieldOffset(0x30)]
    [Source("479AF0 compares its y with the character's facing, 4841A0 hands it over with TargetPosition")]
    public Vector4 TargetRotation;

    /// <summary>This character is part of a pair now</summary>
    [FieldOffset(0x40)]
    [Source("4EF360 sets it in both halves through 4F0D30; 4F0910 leaves the pair when it is set and clears it")]
    public bool IsPaired;

    /// <summary>The character is where the shared animation needs it</summary>
    [FieldOffset(0x41)]
    [Source("4F0C00 sets it once the virtual check for the place succeeds; 4EF360 sets it at once for the half that needs no move")]
    public bool IsInPlace;

    /// <summary>The character is still being brought to TargetPosition</summary>
    [FieldOffset(0x42)]
    [Source("4EF360 sets it through 4F0D00 in one kind of pair; 4F0C00 clears it when the character is in place")]
    public bool IsMovingIntoPlace;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x43)]
    public byte Unk_43;

    /// <summary>Heights and angles are left out of the check whether the pair may start</summary>
    [FieldOffset(0x44)]
    [Source("477FB0 checks nothing but RideParam.dist when it is set; 4EFF40 gives the pair three times PairTimeout")]
    public bool IsOnlyDistanceChecked;
}
