using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::EneDatManImp</summary>
[GameClass("NS_FRPG::EneDatManImp", Vtable = 0x1322B58, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x228)]
    public uint Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x238)]
    public uint Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public byte Unk_260;
}
