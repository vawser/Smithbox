using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldSoundMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldSoundMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2BA8)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x1C)]
    public int Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x2720)]
    public ulong Unk_2720;

    [FieldOffset(0x2870)]
    public int Unk_2870;

    [FieldOffset(0x2878)]
    public ulong Unk_2878;

    [FieldOffset(0x2888)]
    public ulong Unk_2888;

    [FieldOffset(0x28B8)]
    public ulong Unk_28B8;

    [FieldOffset(0x2B20)]
    public ulong Unk_2B20;

    [FieldOffset(0x2BA4)]
    public uint Unk_2BA4;
}
