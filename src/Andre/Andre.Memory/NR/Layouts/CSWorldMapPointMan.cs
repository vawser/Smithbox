using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldMapPointManImplement. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldMapPointManImplement")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct CSWorldMapPointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x388)] public ulong Unk_388;
    [FieldOffset(0x398)] public ulong Unk_398;
}
