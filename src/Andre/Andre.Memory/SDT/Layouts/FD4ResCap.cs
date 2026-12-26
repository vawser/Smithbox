using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4ResCap. Its size isn't known: the struct ends at the last field found. A loaded resource, shared by reference count</summary>
[GameClass("FD4::FD4ResCap")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct FD4ResCap
{
    /// <summary>Name of the resource</summary>
    [FieldOffset(0x8)]
    [Source("25FA4D0 compares it on look-up; 25F76B0 looks files up by it")]
    public FD4ResNameHashString Name;

    /// <summary>The table that holds the resource; null if none</summary>
    [FieldOffset(0x48)]
    [Source("4F1BF0 sets it; 25FA570 clears it when the resource leaves its table")]
    public nint Holder;

    /// <summary>Next resource in the same bucket of the table</summary>
    [FieldOffset(0x50)]
    [Source("25FA4D0 and 25FA570 walk along it")]
    public nint NextInBucket;

    /// <summary>Number of users of the resource</summary>
    [FieldOffset(0x58)]
    [Source("25FA570 frees the resource only when it is 0")]
    public int RefCount;

    /// <summary>Number of holds that keep the resource loaded beside its users</summary>
    [FieldOffset(0x5C)]
    [Source("25FA570 frees the resource only if it is 0 or less; F76CD0 raises it for textures")]
    public int HoldCount;
}
