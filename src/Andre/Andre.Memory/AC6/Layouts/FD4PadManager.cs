using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4PadManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4PadManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15A)]
public unsafe struct FD4PadManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xDC)]
    public byte Unk_DC;

    [FieldOffset(0xDD)]
    public byte Unk_DD;

    [FieldOffset(0xE0)]
    public float Unk_E0;

    [FieldOffset(0xE4)]
    public float Unk_E4;

    [FieldOffset(0xE8)]
    public float Unk_E8;

    [FieldOffset(0x158)]
    public byte Unk_158;

    [FieldOffset(0x159)]
    public byte Unk_159;
}
