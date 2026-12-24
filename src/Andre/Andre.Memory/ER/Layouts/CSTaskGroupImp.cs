using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTaskGroupImp</summary>
[GameClass("CS::CSTaskGroupImp", Vtable = 0x2C06F60, Size = 0x550)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x550)]
public unsafe struct CSTaskGroupImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
