using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FileMan</summary>
[GameClass("NS_FRPG::FileMan", Vtable = 0x1387348, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct FileMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x143)]
    public byte Unk_143;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;
}
