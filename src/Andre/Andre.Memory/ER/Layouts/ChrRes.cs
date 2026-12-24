using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrRes</summary>
[GameClass("CS::ChrRes", Vtable = 0x2A420C8, Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct ChrRes
{
    [FieldOffset(0x0)] public FD4StepBase_ChrRes Base;
    [FieldOffset(0x119)] public byte Unk_119;
    [FieldOffset(0x11A)] public byte Unk_11A;
    [FieldOffset(0x11B)] public byte Unk_11B;
    [FieldOffset(0x11C)] public byte Unk_11C;
    [FieldOffset(0x12C)] public uint Unk_12C;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x16C)] public uint Unk_16C;
}
