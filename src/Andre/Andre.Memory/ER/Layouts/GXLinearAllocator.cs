using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXLinearAllocator</summary>
[GameClass("GXBS::GXLinearAllocator", Vtable = 0x2F29670, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x0)] public DLAllocator Base;
    [FieldOffset(0x28)] [Source("start of the memory handed out one piece after the other")] public nint BufferStart;
    [FieldOffset(0x30)] [Source("goes up with each allocation and down with each free")] public int AllocationCount;
    [FieldOffset(0x38)] [Source("taken around every allocation")] public nint Lock;
}
