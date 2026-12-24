using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldBlockSound</summary>
[GameClass("CS::WorldBlockSound", Vtable = 0x2C83768, Size = 0x70)]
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

    [FieldOffset(0x50)]
    public ulong Unk_50;
}
