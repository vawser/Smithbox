using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSArenaServerInterface. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSArenaServerInterface")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x408)]
public unsafe struct CSArenaServerInterface
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x160)] public byte Unk_160;
    [FieldOffset(0x161)] public byte Unk_161;
    [FieldOffset(0x174)] public ushort Unk_174;
    [FieldOffset(0x178)] public float Unk_178;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x288)] public ulong Unk_288;
    [FieldOffset(0x298)] public ulong Unk_298;
    [FieldOffset(0x2A0)] public ulong Unk_2A0;
    [FieldOffset(0x2A8)] public ulong Unk_2A8;
    [FieldOffset(0x2B0)] public ulong Unk_2B0;
    [FieldOffset(0x368)] public byte Unk_368;
    [FieldOffset(0x370)] public byte Unk_370;
    [FieldOffset(0x378)] public ulong Unk_378;
    [FieldOffset(0x380)] public ulong Unk_380;
    [FieldOffset(0x3C2)] public byte Unk_3C2;
    [FieldOffset(0x3F8)] public ulong Unk_3F8;
    [FieldOffset(0x400)] public ulong Unk_400;
}
