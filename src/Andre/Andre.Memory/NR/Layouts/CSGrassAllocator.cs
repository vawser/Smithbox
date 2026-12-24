using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGrassAllocator. Allocator for grass that counts the bytes in use; the grass manager starts with one</summary>
[GameClass("CS::CSGrassAllocator", Vtable = 0x2C95DA0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSGrassAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator that gives the memory</summary>
    [FieldOffset(0x8)]
    [Source("CD7BE0 and CD7C50 pass each allocation on to it")]
    public nint BaseAllocator;

    /// <summary>Bytes allocated through this allocator</summary>
    [FieldOffset(0x10)]
    [Source("CD7BE0 and CD7C50 add the size of each new block to it")]
    public ulong AllocatedBytes;
}
