using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSThrowNode points to at 0xB0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSThrowNode+B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSThrowNode_B0
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public float Unk_2C;
}
