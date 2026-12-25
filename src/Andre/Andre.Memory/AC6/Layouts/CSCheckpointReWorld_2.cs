using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSCheckpointReWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSCheckpointReWorld")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x171)]
public unsafe struct CSCheckpointReWorld_2
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA8)]
    public byte Unk_A8;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x170)]
    public byte Unk_170;
}
