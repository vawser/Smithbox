using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLLayout</summary>
[GameClass("DLLG::DLLayout", Vtable = 0x30BF658, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLLayout
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
