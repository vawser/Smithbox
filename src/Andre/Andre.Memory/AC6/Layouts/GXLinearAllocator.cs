using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXLinearAllocator</summary>
[GameClass("GXBS::GXLinearAllocator", Vtable = 0x3E76048, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Start of the memory handed out one piece after the other.</summary>
    [FieldOffset(0x28)]
    [Source("function 24A2E00 allocates it from the heap it is given")]
    public nint BufferStart;

    /// <summary>Allocations since everything was last freed.</summary>
    [FieldOffset(0x30)]
    [Source("function 24A2B00 adds 1 for every allocation; 24A2CC0 clears it when everything is freed")]
    public int AllocationCount;

    [FieldOffset(0x38)]
    [Source("constructor 24A29F0 builds it in place; 24A2B00 takes it around every allocation")]
    public DLPlainLightMutex Lock;
}
