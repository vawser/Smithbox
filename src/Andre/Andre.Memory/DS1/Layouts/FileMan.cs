using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FileMan</summary>
[GameClass("NS_FRPG::FileMan", Vtable = 0xDAF1F4, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct FileMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xFB)]
    public byte Unk_FB;

    [FieldOffset(0xFC)]
    public uint Unk_FC;

    [FieldOffset(0x100)]
    public uint Unk_100;
}
