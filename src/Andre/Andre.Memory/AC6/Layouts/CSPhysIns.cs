using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPhysIns. Base of the physics of one object: character ragdoll or asset</summary>
[GameClass("CS::CSPhysIns", Vtable = 0x3ACA7C0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSPhysIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of the owner, 2 = character</summary>
    [FieldOffset(0x8)]
    [Source("constructor 148E030 stores its argument; 14BDE90 and 14C4DD0 take the owner as a character when it is 2")]
    public ushort OwnerType;

    /// <summary>What changed: 1 anything, 2 bodies, 4 constraints</summary>
    [FieldOffset(0xA)]
    [Source("148E160 has the world handle it; 14C3830 and 14A37D0 set 2 and 4 for bodies and constraints; 149F800 skips the object when bit 0 is off")]
    public ushort DirtyFlags;

    /// <summary>Object the physics belong to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 148E030 stores its argument; 14C4DD0 reads the character's state from it")]
    public nint Owner;

    /// <summary>Physics world the object is in</summary>
    [FieldOffset(0x18)]
    [Source("8A5590 stores it when the object joins the world (14AAAA0)")]
    public CSPhysWorld* PhysWorld;
}
