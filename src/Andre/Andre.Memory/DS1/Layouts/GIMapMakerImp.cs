using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::GIMapMakerImp</summary>
[GameClass("NS_FRPG::GIMapMakerImp", Vtable = 0xD70A48, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct GIMapMakerImp
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x128)]
    public float Unk_128;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x159)]
    public byte Unk_159;

    [FieldOffset(0x15C)]
    public uint Unk_15C;

    [FieldOffset(0x160)]
    public uint Unk_160;

    [FieldOffset(0x174)]
    public uint Unk_174;
}
