using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBirdMovePointManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBirdMovePointManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D9)]
public unsafe struct CSBirdMovePointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x2D8)] public byte Unk_2D8;
}
