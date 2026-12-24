using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventBloodStainCtrl</summary>
[GameClass("CS::CSEventBloodStainCtrl", Vtable = 0x2A76AB0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventBloodStainCtrl
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
}
