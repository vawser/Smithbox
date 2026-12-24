using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldHitManImp</summary>
[GameClass("CS::WorldHitManImp", Vtable = 0x2C36420, Size = 0xE050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE050)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public int Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0xDE40)] public ulong Unk_DE40;
    [FieldOffset(0xDF30)] public int Unk_DF30;
    [FieldOffset(0xDF38)] public ulong Unk_DF38;
    [FieldOffset(0xDF40)] public Vector4 Unk_DF40;
    [FieldOffset(0xDF50)] public Vector4 Unk_DF50;
    [FieldOffset(0xDF60)] public Vector4 Unk_DF60;
    [FieldOffset(0xDF70)] public Vector4 Unk_DF70;
    [FieldOffset(0xE008)] public ulong Unk_E008;
    [FieldOffset(0xE020)] public ulong Unk_E020;
    [FieldOffset(0xE030)] public ulong Unk_E030;
    [FieldOffset(0xE038)] public ulong Unk_E038;
}
