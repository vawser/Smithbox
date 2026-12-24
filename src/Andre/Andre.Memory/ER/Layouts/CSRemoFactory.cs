using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoFactory</summary>
[GameClass("CS::CSRemoFactory", Vtable = 0x2B59E80, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSRemoFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
