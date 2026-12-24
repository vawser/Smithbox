using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MtdMan</summary>
[GameClass("NS_FRPG::MtdMan", Vtable = 0x1302FD8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct MtdMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
