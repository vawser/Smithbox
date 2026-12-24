using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomNonActiveBlockManagerImp</summary>
[GameClass("CS::GeomNonActiveBlockManagerImp", Vtable = 0x2A8CF58, Size = 0x820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x820)]
public unsafe struct GeomNonActiveBlockManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x818)] public ulong Unk_818;
}
