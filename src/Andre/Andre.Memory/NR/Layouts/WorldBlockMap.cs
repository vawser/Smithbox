using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockMap</summary>
[GameClass("CS::WorldBlockMap", Vtable = 0x2C37230, Size = 0x1F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F8)]
public unsafe struct WorldBlockMap
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x1C)] public byte Unk_1C;
    [FieldOffset(0x1D)] public byte Unk_1D;
    [FieldOffset(0x1F)] public byte Unk_1F;
    [FieldOffset(0xA8)] public uint Unk_A8;
    [FieldOffset(0xE8)] public int Unk_E8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public int Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x110)] public CSGrowableNodePool_MapIns GrowableNodePool_MapIns;
    [FieldOffset(0x13C)] public uint Unk_13C;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public uint Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1CB)] public byte Unk_1CB;
}
