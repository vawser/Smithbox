using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>EneDatMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EneDatMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x279)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x230)]
    public uint Unk_230;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public uint Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x268)]
    public ulong Unk_268;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x278)]
    public byte Unk_278;
}
