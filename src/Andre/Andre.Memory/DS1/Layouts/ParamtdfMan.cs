using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ParamtdfMan</summary>
[GameClass("NS_FRPG::ParamtdfMan", Vtable = 0xDAAE48, Size = 0x2C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C)]
public unsafe struct ParamtdfMan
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

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
