using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXBS::GXToneMapFilter points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXBS::GXToneMapFilter+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXToneMapFilter_28
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0xB4)]
    public uint Unk_B4;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x118)]
    public byte Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
