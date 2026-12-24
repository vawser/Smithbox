using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFgEgtIns</summary>
[GameClass("CS::CSFgEgtIns", Vtable = 0x29D32F8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSFgEgtIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public nint Unk_8;
}
