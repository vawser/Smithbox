using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4BasicHashString&lt;FD4::FD4ResNameHashStringTraits&gt;. Name of a resource together with its hash</summary>
[GameClass("FD4::FD4BasicHashString<FD4::FD4ResNameHashStringTraits>", Vtable = 0x2BDC550, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct FD4ResNameHashString
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The name</summary>
    [FieldOffset(0x8)]
    [Source("destructors 10B2F0 and E2D380 free it as a string; 10A3D0 copies the name into it")]
    public DLString Text;

    /// <summary>Hash of the name</summary>
    [FieldOffset(0x38)]
    [Source("constructor 10B190 clears it; 10A3D0 copies the hash of the name into it and picks the bucket with it")]
    public uint Hash;

    /// <summary>True if the hash must still be made from the name</summary>
    [FieldOffset(0x3C)]
    [Source("constructor 10B190 sets it, as no hash was made yet; 10A3D0 copies it together with Hash")]
    public bool IsHashOutdated;
}
