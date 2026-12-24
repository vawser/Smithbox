using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXLinearAllocator</summary>
[GameClass("GXBS::GXLinearAllocator", Vtable = 0x2F29670, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x0)]
    public DLAllocator Base;

    [FieldOffset(0x28)]
    [Source("start of the memory handed out one piece after the other")]
    public nint BufferStart;

    /// <summary>Allocations since everything was last freed</summary>
    [FieldOffset(0x30)]
    [Source("goes up with each allocation; freeing one piece (1AF7800) does nothing, freeing all (1AF7810) sets it to 0")]
    public int AllocationCount;

    [FieldOffset(0x38)]
    [Source("taken around every allocation")]
    public nint Lock;
}
