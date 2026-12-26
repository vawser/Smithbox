using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FNAllocator. Allocator given to the font library, with a count of the open allocations</summary>
[GameClass("NS_SPRJ::FNAllocator", Vtable = 0x2B33A78, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FNAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of allocations not yet freed</summary>
    [FieldOffset(0x8)]
    [Source("E933F0 raises it for each allocation; destructor E93280 waits until it is 0; debug name m_allocated_count")]
    public long AllocationCount;

    /// <summary>Longest wait for the last allocations at the end, in milliseconds</summary>
    [FieldOffset(0x10)]
    [Source("destructor E93280 waits this long for the count to become 0, then goes on")]
    public int CloseTimeout;

    /// <summary>
    /// Allocator that does the work<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("E933F0 passes the allocation on to it")]
    public nint Allocator;
}
