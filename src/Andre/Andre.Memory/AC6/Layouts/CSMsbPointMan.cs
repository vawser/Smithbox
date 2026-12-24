using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMsbPointMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMsbPointMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15F0)]
public unsafe struct CSMsbPointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0x15E0)]
    public ulong Unk_15E0;

    [FieldOffset(0x15E8)]
    public ulong Unk_15E8;
}
