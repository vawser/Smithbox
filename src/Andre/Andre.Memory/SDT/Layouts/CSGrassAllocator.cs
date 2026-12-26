using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSGrassAllocator. Allocator for grass that counts the bytes in use</summary>
[GameClass("NS_SPRJ::CSGrassAllocator", Vtable = 0x2B61CB0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSGrassAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Allocator that does the work<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor F88030 stores its argument; every virtual passes the call on to it")]
    public nint BaseAllocator;

    /// <summary>Bytes allocated through this allocator</summary>
    [FieldOffset(0x10)]
    [Source("F88180 and F881D0 add the size of each new block to it, F88290 takes it off again")]
    public ulong AllocatedBytes;
}
