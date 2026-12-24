using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldHitManImp</summary>
[GameClass("CS::WorldHitManImp", Vtable = 0x2A91AF0, Size = 0x15310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15310)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x1C)] public int Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public int Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x150E0)] public ulong Unk_150E0;
    [FieldOffset(0x151F0)] public int Unk_151F0;
    [FieldOffset(0x15200)] public Vector4 Unk_15200;
    [FieldOffset(0x15210)] public Vector4 Unk_15210;
    [FieldOffset(0x15220)] public Vector4 Unk_15220;
    [FieldOffset(0x15230)] public Vector4 Unk_15230;
    [FieldOffset(0x15250)] public ulong Unk_15250;
    [FieldOffset(0x15258)] public ulong Unk_15258;
    [FieldOffset(0x152C0)] public ulong Unk_152C0;
    [FieldOffset(0x152C8)] public ulong Unk_152C8;
    [FieldOffset(0x152E0)] public ulong Unk_152E0;
    [FieldOffset(0x152E8)] public ulong Unk_152E8;
    [FieldOffset(0x152F0)] public ulong Unk_152F0;
    [FieldOffset(0x152F8)] public ulong Unk_152F8;
    [FieldOffset(0x15300)] public float Unk_15300;
}
