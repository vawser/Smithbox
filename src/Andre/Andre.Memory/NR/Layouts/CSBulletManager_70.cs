using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBulletManagerImp points to at 0x70. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSBulletManagerImp+70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSBulletManager_70
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x30)] public float Unk_30;
    [FieldOffset(0x34)] public float Unk_34;
    [FieldOffset(0x38)] public byte Unk_38;
    [FieldOffset(0x39)] public byte Unk_39;
    [FieldOffset(0x3C)] public float Unk_3C;
}
