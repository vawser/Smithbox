using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MapItemMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MapItemMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public byte Unk_D8;
    [FieldOffset(0xDC)] public uint Unk_DC;
}
