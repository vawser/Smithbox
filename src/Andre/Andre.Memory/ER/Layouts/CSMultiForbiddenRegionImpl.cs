using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMultiForbiddenRegionImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMultiForbiddenRegionImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSMultiForbiddenRegionImpl
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x30)] public byte Unk_30;
    [FieldOffset(0x40)] public uint Unk_40;
}
