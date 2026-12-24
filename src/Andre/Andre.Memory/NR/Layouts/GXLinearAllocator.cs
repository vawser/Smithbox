using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXLinearAllocator. Hands out memory one piece after the other.</summary>
[GameClass("GXBS::GXLinearAllocator", Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x28)]
    [Source("start of the memory handed out one piece after the other")]
    public nint BufferStart;

    /// <summary>Allocations since everything was last freed.</summary>
    [FieldOffset(0x30)]
    [Source("functions 1CB2730 and 1CB27A0 raise it with each allocation; freeing one piece (1CB28E0) does nothing, freeing all (1CB28F0) sets it to 0")]
    public int AllocationCount;

    [FieldOffset(0x38)]
    [Source("functions 1CB2730 and 1CB27A0 take it around every allocation")]
    public nint Lock;
}
