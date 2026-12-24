using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldBlockSound</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x2B5E2D0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct WorldBlockSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
