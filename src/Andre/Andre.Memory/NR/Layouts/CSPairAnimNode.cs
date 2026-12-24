using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPairAnimNode. Its size isn't known: the struct ends at the last field found. One character's half of a throw or a ride</summary>
[GameClass("CS::CSPairAnimNode", Vtable = 0x2C19CC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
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

    [FieldOffset(0x41)]
    public byte Unk_41;

    [FieldOffset(0x42)]
    public ushort Unk_42;
}
