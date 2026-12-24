using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockChr</summary>
[GameClass("CS::WorldBlockChr", Vtable = 0x2A51538, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct WorldBlockChr
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x78)]
    public ChrSet ChrSet;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public byte Unk_100;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x140)]
    public ulong Unk_140;
}
