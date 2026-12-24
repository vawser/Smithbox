using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CSMenuMan points to at 0x6D8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CSMenuMan+6D8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSMenuMan_6D8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;
}
