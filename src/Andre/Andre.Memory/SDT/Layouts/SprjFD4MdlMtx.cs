using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4MdlMtx. Matrices of the nodes of a model</summary>
[GameClass("NS_SPRJ::SprjFD4MdlMtx", Vtable = 0x2B579D8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjFD4MdlMtx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the matrices</summary>
    [FieldOffset(0x8)]
    [Source("F5CEE0 stores its argument; F5E790 frees the matrices through it")]
    public nint Allocator;

    /// <summary>Number of matrices</summary>
    [FieldOffset(0x14)]
    [Source("F353A0 refuses an index from it on")]
    public uint MatrixCount;

    /// <summary>The matrices, 48 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("F353A0 reads three rows of 16 bytes for an index")]
    public nint Matrices;
}
