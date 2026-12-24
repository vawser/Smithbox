using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MsbMan</summary>
[GameClass("NS_FRPG::MsbMan", Vtable = 0x1370A80, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct MsbMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
