using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PadManipulator</summary>
[GameClass("NS_SPRJ::PadManipulator", Vtable = 0x29D4B30, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    [FieldOffset(0x340)]
    public Vector4 Unk_340;

    [FieldOffset(0x350)]
    public nint Unk_350;

    [FieldOffset(0x358)]
    public nint Unk_358;

    [FieldOffset(0x360)]
    public uint Unk_360;

    [FieldOffset(0x364)]
    public byte Unk_364;

    [FieldOffset(0x368)]
    public float Unk_368;

    [FieldOffset(0x40C)]
    public uint Unk_40C;

    [FieldOffset(0x410)]
    public float Unk_410;

    [FieldOffset(0x420)]
    public float Unk_420;

    [FieldOffset(0x424)]
    public byte Unk_424;

    [FieldOffset(0x428)]
    public float Unk_428;

    [FieldOffset(0x42C)]
    public float Unk_42C;

    [FieldOffset(0x430)]
    public byte Unk_430;

    [FieldOffset(0x431)]
    public byte Unk_431;

    [FieldOffset(0x432)]
    public byte Unk_432;

    [FieldOffset(0x433)]
    public byte Unk_433;

    [FieldOffset(0x434)]
    public float Unk_434;

    [FieldOffset(0x438)]
    public byte Unk_438;

    [FieldOffset(0x439)]
    public byte Unk_439;

    [FieldOffset(0x43C)]
    public float Unk_43C;
}
