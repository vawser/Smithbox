using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What FD4HkClothManager points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("FD4HkClothManager+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct FD4HkClothManager_10
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public byte Unk_108;

    [FieldOffset(0x109)]
    public byte Unk_109;

    [FieldOffset(0x10C)]
    public float Unk_10C;
}
