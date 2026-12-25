using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FNAllocator. Allocator given to the font library, with a count of the open allocations</summary>
[GameClass("CS::FNAllocator", Vtable = 0x3A11C58, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FNAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of allocations not yet freed</summary>
    [FieldOffset(0x8)]
    [Source("116D2A0, 116D330 and 116D360 count it up, 116D300 down; destructor 116D1B0 waits for 0")]
    public long AllocationCount;

    /// <summary>Longest wait for the last allocations at the end, in milliseconds</summary>
    [FieldOffset(0x10)]
    [Source("destructor 116D1B0 waits this long for the count to become 0, then goes on")]
    public int CloseTimeout;

    /// <summary>
    /// Allocator that does the work<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("116D2A0 and 116D300 pass every call on to it")]
    public nint Allocator;
}
