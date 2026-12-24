using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEmkSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEmkSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct CSEmkSystem
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
