using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPhysIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPhysIns", Vtable = 0x2C9EC98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSPhysIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of the owner, 2 = character</summary>
    [FieldOffset(0x8)]
    [Source("DB5940 takes the owner as a character when it is 2")]
    public short OwnerType;

    /// <summary>What changed: 1 anything, 2 bodies, 4 constraints</summary>
    [FieldOffset(0xA)]
    [Source("DA2590 sets 1 when the object is put in the world's update list; DB4630 adds 4 for constraints and 2 for bodies")]
    public ushort DirtyFlags;

    /// <summary>Object the physics belong to</summary>
    [FieldOffset(0x10)]
    [Source("DA24E0 stores its argument; DB5940 uses it as the character when +8 is 2")]
    public nint Owner;

    /// <summary>Physics world the object is in</summary>
    [FieldOffset(0x18)]
    [Source("DA24F9 stores it; DA2590 adds the object to its update list")]
    public CSPhysWorld* PhysWorld;
}
