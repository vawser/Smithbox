using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayGhostIns</summary>
[GameClass("CS::ReplayGhostIns", Vtable = 0x2A4E558, Size = 0x760)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x760)]
public unsafe struct ReplayGhostIns
{
    [FieldOffset(0x0)] public PlayerIns Base;
    [FieldOffset(0x740)] public ulong Unk_740;
    [FieldOffset(0x74C)] public uint Unk_74C;
    [FieldOffset(0x750)] public float Unk_750;
    [FieldOffset(0x754)] public byte Unk_754;
    [FieldOffset(0x755)] public ushort Unk_755;
}
