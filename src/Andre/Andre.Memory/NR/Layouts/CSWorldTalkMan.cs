using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldTalkManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldTalkManImpl", Vtable = 0x2CDF170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7318)]
public unsafe struct CSWorldTalkMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public int Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x7180)] public ulong Unk_7180;
    [FieldOffset(0x7270)] public int Unk_7270;
    [FieldOffset(0x7278)] public ulong Unk_7278;
    [FieldOffset(0x7280)] public ulong Unk_7280;
    [FieldOffset(0x7288)] public ulong Unk_7288;
    [FieldOffset(0x7290)] public byte Unk_7290;
    [FieldOffset(0x7294)] public uint Unk_7294;
    [FieldOffset(0x7298)] public byte Unk_7298;
    [FieldOffset(0x7299)] public byte Unk_7299;
    [FieldOffset(0x72A0)] public uint Unk_72A0;
    [FieldOffset(0x72A8)] public ulong Unk_72A8;
    [FieldOffset(0x72B0)] public uint Unk_72B0;
    [FieldOffset(0x72B4)] public float Unk_72B4;
    [FieldOffset(0x72BC)] public float Unk_72BC;
    [FieldOffset(0x72C0)] public float Unk_72C0;
    [FieldOffset(0x72C4)] public float Unk_72C4;
    [FieldOffset(0x72C8)] public float Unk_72C8;
    [FieldOffset(0x72CC)] public byte Unk_72CC;
    [FieldOffset(0x72D0)] public Vector4 Unk_72D0;
    [FieldOffset(0x72F0)] public ulong Unk_72F0;
    [FieldOffset(0x7306)] public sbyte Unk_7306;
    [FieldOffset(0x7310)] public ulong Unk_7310;
}
