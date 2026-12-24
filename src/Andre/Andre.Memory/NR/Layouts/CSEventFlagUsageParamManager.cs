using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagUsageParamManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagUsageParamManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct CSEventFlagUsageParamManager
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public byte Unk_60;
}
