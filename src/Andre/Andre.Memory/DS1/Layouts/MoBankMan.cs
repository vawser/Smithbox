using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MoBankMan</summary>
[GameClass("NS_FRPG::MoBankMan", Vtable = 0xD95CC4, Size = 0x24)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct MoBankMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;
}
