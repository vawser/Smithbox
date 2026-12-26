using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPhysIns</summary>
[GameClass("NS_SPRJ::FrpgPhysIns", Vtable = 0x2A06F08, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FrpgPhysIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of the owner, 2 = character</summary>
    [FieldOffset(0x8)]
    [Source("constructor 9435B0 sets it; 952060 treats Owner as a character when it is 2")]
    public short OwnerType;

    /// <summary>What changed: 1 anything, 2 bodies, 4 constraints</summary>
    [FieldOffset(0xA)]
    [Source("bits set after changes in 957010 and 956CC0")]
    public ushort DirtyFlags;

    /// <summary>The character or object the physics belongs to</summary>
    [FieldOffset(0x10)]
    [Source("constructor 9435B0 stores it; 952060 asks it for the character when OwnerType is 2")]
    public nint Owner;

    /// <summary>Physics world it was added to, null when it isn't in one</summary>
    [FieldOffset(0x18)]
    [Source("943800 and 954DB0 call the physics world's functions 94C410 and 9507D0 on it, giving them this")]
    public FrpgPhysWorld* PhysWorld;
}
