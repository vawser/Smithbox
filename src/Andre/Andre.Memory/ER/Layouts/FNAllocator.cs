using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FNAllocator. Allocator given to the font library, with a count of the open allocations</summary>
[GameClass("CS::FNAllocator", Vtable = 0x2B3BFF0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FNAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of allocations not yet freed</summary>
    [FieldOffset(0x8)]
    [Source("A13400, A13490 and A134C0 count it up, A13460 down; destructor A13310 waits for 0")]
    public long AllocationCount;

    /// <summary>Longest wait for the last allocations at the end, in milliseconds</summary>
    [FieldOffset(0x10)]
    [Source("destructor A13310 waits this long for the count to become 0, then goes on")]
    public int CloseTimeout;

    /// <summary>
    /// Allocator that does the work<br/>
    /// Points to a DLKR::DLAllocator<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("A13400 and A13460 pass every call on to it")]
    public nint Allocator;
}
