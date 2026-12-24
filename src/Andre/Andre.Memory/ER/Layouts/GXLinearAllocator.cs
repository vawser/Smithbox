using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXLinearAllocator</summary>
[GameClass("GXBS::GXLinearAllocator", Vtable = 0x2F29670, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXLinearAllocator
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public uint Unk_30;
}
