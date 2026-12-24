using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSTeamSessionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSTeamSessionManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSTeamSessionManager
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0xC)]
    public uint Unk_C;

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

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x70)]
    public byte Unk_70;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x73)]
    public byte Unk_73;

    [FieldOffset(0x74)]
    public byte Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
