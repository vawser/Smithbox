using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrCamParamImp</summary>
[GameClass("NS_SPRJ::ChrCamParamImp", Vtable = 0x29A7228, Size = 0x400)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x400)]
public unsafe struct ChrCamParamImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public Vector4 Unk_8;
    [FieldOffset(0x18)] public Vector4 Unk_18;
    [FieldOffset(0x28)] public Vector4 Unk_28;
    [FieldOffset(0x38)] public Vector4 Unk_38;
    [FieldOffset(0x48)] public Vector4 Unk_48;
    [FieldOffset(0x58)] public Vector4 Unk_58;
    [FieldOffset(0x68)] public Vector4 Unk_68;
    [FieldOffset(0x78)] public Vector4 Unk_78;
    [FieldOffset(0x88)] public Vector4 Unk_88;
    [FieldOffset(0x98)] public Vector4 Unk_98;
    [FieldOffset(0xA8)] public Vector4 Unk_A8;
    [FieldOffset(0xB8)] public Vector4 Unk_B8;
    [FieldOffset(0xC8)] public Vector4 Unk_C8;
    [FieldOffset(0xD8)] public Vector4 Unk_D8;
    [FieldOffset(0x3CC)] public uint Unk_3CC;
}
