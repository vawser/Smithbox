using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapManImp</summary>
[GameClass("CS::WorldMapManImp", Vtable = 0x2C37300, Size = 0x10350)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10350)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public int Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public WorldBlockMap* WorldBlockMap;
    [FieldOffset(0x40)] public int Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public int Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x90)] public int Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0x102F8)] public ulong Unk_102F8;
    [FieldOffset(0x10310)] public ulong Unk_10310;
    [FieldOffset(0x10318)] public ulong Unk_10318;
    [FieldOffset(0x10340)] public ulong Unk_10340;
    [FieldOffset(0x10348)] public byte Unk_10348;
}
