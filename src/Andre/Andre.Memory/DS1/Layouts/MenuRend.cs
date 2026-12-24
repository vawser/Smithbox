using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MenuRend</summary>
[GameClass("NS_FRPG::MenuRend", Vtable = 0xDD0608, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct MenuRend
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x24)]
    public uint Unk_24;
}
