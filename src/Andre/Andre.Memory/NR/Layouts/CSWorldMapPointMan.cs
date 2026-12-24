using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldMapPointManImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldMapPointManImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct CSWorldMapPointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x11C)] public uint Unk_11C;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x148)] public uint Unk_148;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x388)] public ulong Unk_388;
    [FieldOffset(0x398)] public ulong Unk_398;
}
