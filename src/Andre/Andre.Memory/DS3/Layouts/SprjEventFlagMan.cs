using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjEventFlagMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjEventFlagMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct SprjEventFlagMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public uint Unk_220;

    [FieldOffset(0x224)]
    public uint Unk_224;

    [FieldOffset(0x228)]
    public byte Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;
}
