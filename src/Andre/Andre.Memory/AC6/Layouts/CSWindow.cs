using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWindow. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWindow")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A1)]
public unsafe struct CSWindow
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0x60)]
    public byte Unk_60;

    [FieldOffset(0x67)]
    public byte Unk_67;

    [FieldOffset(0x68)]
    public ushort Unk_68;

    [FieldOffset(0x6C)]
    public ulong Unk_6C;

    [FieldOffset(0x74)]
    public ulong Unk_74;

    [FieldOffset(0x7C)]
    public ulong Unk_7C;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1A0)]
    public byte Unk_1A0;
}
