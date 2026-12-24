using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x68. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MapItemManImpl+68")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF9)]
public unsafe struct MapItemMan_68
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0xCA)] public ushort Unk_CA;
    [FieldOffset(0xF8)] public byte Unk_F8;
}
