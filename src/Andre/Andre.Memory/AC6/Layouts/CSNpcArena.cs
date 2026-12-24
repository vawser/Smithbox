using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSNpcArena. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSNpcArena")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct CSNpcArena
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x38)]
    public byte Unk_38;
}
