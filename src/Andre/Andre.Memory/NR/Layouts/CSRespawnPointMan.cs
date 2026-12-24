using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRespawnPointManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRespawnPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D0)]
public unsafe struct CSRespawnPointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x30)] public Vector4 Unk_30;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x48)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x270)] public ulong Unk_270;
    [FieldOffset(0x278)] public ulong Unk_278;
    [FieldOffset(0x280)] public ulong Unk_280;
    [FieldOffset(0x298)] public ulong Unk_298;
    [FieldOffset(0x2A0)] public ulong Unk_2A0;
    [FieldOffset(0x2A8)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask_2A8;
}
