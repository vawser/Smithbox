using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayManipulator</summary>
[GameClass("CS::ReplayManipulator", Vtable = 0x2A30DB0, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct ReplayManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    [FieldOffset(0xD0)]
    public Vector4 Unk_D0;

    [FieldOffset(0xE0)]
    public Vector4 Unk_E0;

    [FieldOffset(0xF0)]
    public Vector4 Unk_F0;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public float Unk_108;

    [FieldOffset(0x10D)]
    public byte Unk_10D;

    [FieldOffset(0x110)]
    public float Unk_110;

    [FieldOffset(0x114)]
    public float Unk_114;

    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    [FieldOffset(0x130)]
    public byte Unk_130;

    [FieldOffset(0x132)]
    public byte Unk_132;

    [FieldOffset(0x138)]
    public nint Unk_138;

    [FieldOffset(0x140)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    [FieldOffset(0x14C)]
    public byte Unk_14C;

    [FieldOffset(0x14E)]
    public byte Unk_14E;
}
