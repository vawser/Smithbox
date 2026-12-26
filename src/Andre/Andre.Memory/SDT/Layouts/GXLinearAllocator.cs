using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXLinearAllocator</summary>
[GameClass("GXBS::GXLinearAllocator", Vtable = 0x3249C18, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the memory handed out one piece after the other.</summary>
    [FieldOffset(0x28)]
    [Source("cleared by constructor 2216B0; 221740 frees it")]
    public nint BufferStart;

    /// <summary>Allocations since everything was last freed.</summary>
    [FieldOffset(0x30)]
    [Source("221940 raises it with every piece handed out; cleared by 2216B0")]
    public int AllocationCount;

    [FieldOffset(0x38)]
    [Source("221940 takes it around every allocation; constructor 2216B0")]
    public DLPlainSpinLock Lock;
}
