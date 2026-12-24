using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>What KatanaMainApp points to at 0x360. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("KatanaMainApp+360")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19C)]
public unsafe struct KatanaMainApp_360
{
    [FieldOffset(0x8)]
    public float Unk_8;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0x108)]
    public uint Unk_108;

    [FieldOffset(0x120)]
    public uint Unk_120;

    [FieldOffset(0x168)]
    public float Unk_168;

    [FieldOffset(0x198)]
    public float Unk_198;
}
