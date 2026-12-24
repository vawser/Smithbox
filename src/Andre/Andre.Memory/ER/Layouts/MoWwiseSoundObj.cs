using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MoWwiseSoundObj</summary>
[GameClass("CS::MoWwiseSoundObj", Vtable = 0x2BCB8D0, Size = 0x730)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x730)]
public unsafe struct MoWwiseSoundObj
{
    [FieldOffset(0x0)] public DLReferenceCountObject Base;
    [FieldOffset(0x9C)] public float Unk_9C;
    [FieldOffset(0xA0)] public MOGameObject MOGameObject;
    [FieldOffset(0x100)] public MOEmitterObject MOEmitterObject;
    [FieldOffset(0x160)] public byte Unk_160;
    [FieldOffset(0x170)] public CSFixedList_PlayingSoundInfo_32 FixedList_PlayingSoundInfo_32;
    [FieldOffset(0x698)] public ulong Unk_698;
    [FieldOffset(0x6B0)] public uint Unk_6B0;
    [FieldOffset(0x6C0)] public Vector4 Unk_6C0;
    [FieldOffset(0x6D7)] public byte Unk_6D7;
    [FieldOffset(0x708)] public ulong Unk_708;
    [FieldOffset(0x710)] public ulong Unk_710;
}
