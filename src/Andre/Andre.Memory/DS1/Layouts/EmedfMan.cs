using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::EmedfMan</summary>
[GameClass("NS_FRPG::EmedfMan", Vtable = 0xDDCB1C, Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct EmedfMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public uint Unk_18;
}
