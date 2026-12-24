using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::EmevdMan</summary>
[GameClass("NS_FRPG::EmevdMan", Vtable = 0xDDC964, Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct EmevdMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public uint Unk_18;
}
