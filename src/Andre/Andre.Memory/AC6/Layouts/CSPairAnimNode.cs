using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPairAnimNode. One character's half of a throw or a ride</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x3838360, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSPairAnimNode
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character this half belongs to</summary>
    [FieldOffset(0x10)]
    [Source("getter 95EC20 returns it and the ride code reads its modules")]
    public ChrIns* Owner;

    /// <summary>Handle of the other character of the pair</summary>
    [FieldOffset(0x18)]
    [Source("getter 95EC70 and update 95EE10 look the character with this handle up; 95EB00 sets -1")]
    public ulong PartnerHandle;

    /// <summary>Position the character is brought to for the shared animation</summary>
    [FieldOffset(0x20)]
    [Source("8F8260 measures the character's distance to it, 8F7860 hands it over with TargetRotation")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character is brought to for the shared animation, in radians</summary>
    [FieldOffset(0x30)]
    [Source("8F8260 compares its y with the character's facing, 8F7860 hands it over with TargetPosition")]
    public Vector4 TargetRotation;

    /// <summary>This character is part of a pair now</summary>
    [FieldOffset(0x40)]
    [Source("95D540 sets it in both halves through 95EF40; 95EB00 leaves the pair when it is set and clears it")]
    public bool IsPaired;

    /// <summary>The character is where the shared animation needs it</summary>
    [FieldOffset(0x41)]
    [Source("95EE10 sets it once the virtual check for the place succeeds; 95D540 sets it at once for the half that needs no move")]
    public bool IsInPlace;

    /// <summary>The character is still being brought to TargetPosition</summary>
    [FieldOffset(0x42)]
    [Source("95D540 and 95D910 set it through 95EF10; 95EE10 clears it when the character is in place")]
    public bool IsMovingIntoPlace;

    /// <summary>Like IsMovingIntoPlace, but all of the way is made in one update</summary>
    [FieldOffset(0x43)]
    [Source("inferred: 95D540 sets it through 95EF30 in the half that has to come to the other; 8F7860 then moves the character the whole way at once")]
    public bool IsSnappingIntoPlace;

    /// <summary>The pair may wait three times as long, and a rider is put in place at once</summary>
    [FieldOffset(0x44)]
    [Source("getter 95ECF0, by which 95E490 gives the pair three times PairTimeout; ride code 8E7CA0 moves the character the whole way at once with it, else a fifth of the way; nothing but the constructor was found to write it")]
    public bool HasLongTimeout;
}
