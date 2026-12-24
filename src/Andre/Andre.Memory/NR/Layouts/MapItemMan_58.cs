using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MapItemManImpl points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MapItemManImpl+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFA)]
public unsafe struct MapItemMan_58
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0xB0)] public float Unk_B0;
    [FieldOffset(0xBC)] public float Unk_BC;
    [FieldOffset(0xCA)] public ushort Unk_CA;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF8)] public byte Unk_F8;
    [FieldOffset(0xF9)] public byte Unk_F9;
}
