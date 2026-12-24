using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPhysIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPhysIns", Vtable = 0x2B97CF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSPhysIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Kind of the owner, 2 = character</summary>
    [FieldOffset(0x8)]
    [Source("C7BE50 takes the owner as a character when it is 2")]
    public short OwnerType;

    /// <summary>What changed: 1 anything, 2 bodies, 4 constraints</summary>
    [FieldOffset(0xA)]
    [Source("set in C7BC20, handled and cleared in C7AE40")]
    public ushort DirtyFlags;

    /// <summary>Object the physics belong to</summary>
    [FieldOffset(0x10)]
    [Source("used as the character by C7BE50")]
    public nint Owner;

    /// <summary>Physics world the object is in</summary>
    [FieldOffset(0x18)]
    [Source("set from the Havok manager in the constructor")]
    public CSPhysWorld* PhysWorld;
}
