using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::StageRend</summary>
[GameClass("NS_SPRJ::StageRend", Vtable = 0x2B8C028, Size = 0x610)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x610)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x38)]
    public nint Unk_38;

    [FieldOffset(0x40)]
    public SprjPersCam* PersCam;

    [FieldOffset(0x48)]
    public SprjPersCam* PersCam_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Points to a GXSG::GXVisbTester</summary>
    [FieldOffset(0x60)]
    public nint GXVisbTester;

    [FieldOffset(0x70)]
    public GXViewVolume GXViewVolume;

    [FieldOffset(0x350)]
    public ulong Unk_350;

    [FieldOffset(0x358)]
    public SprjFD4SceneDrawParam SceneDrawParam;

    [FieldOffset(0x560)]
    public nint Unk_560;

    [FieldOffset(0x568)]
    public byte Unk_568;

    [FieldOffset(0x56C)]
    public float Unk_56C;

    [FieldOffset(0x570)]
    public ulong Unk_570;

    [FieldOffset(0x578)]
    public ulong Unk_578;

    [FieldOffset(0x580)]
    public byte Unk_580;

    [FieldOffset(0x588)]
    public Vector4 Unk_588;

    [FieldOffset(0x598)]
    public Vector4 Unk_598;

    [FieldOffset(0x5A8)]
    public Vector4 Unk_5A8;

    [FieldOffset(0x5C1)]
    public byte Unk_5C1;

    [FieldOffset(0x5C2)]
    public byte Unk_5C2;

    [FieldOffset(0x5C3)]
    public byte Unk_5C3;

    [FieldOffset(0x5C4)]
    public byte Unk_5C4;

    [FieldOffset(0x5C5)]
    public byte Unk_5C5;

    [FieldOffset(0x5C6)]
    public byte Unk_5C6;

    [FieldOffset(0x5D0)]
    public Vector4 Unk_5D0;

    [FieldOffset(0x5E0)]
    public nint Unk_5E0;

    /// <summary>Points to a NS_SPRJ::CSColorChecker</summary>
    [FieldOffset(0x5E8)]
    public nint ColorChecker;

    [FieldOffset(0x5F0)]
    public byte Unk_5F0;

    [FieldOffset(0x5F1)]
    public byte Unk_5F1;

    [FieldOffset(0x5F2)]
    public byte Unk_5F2;

    [FieldOffset(0x5F8)]
    public nint Unk_5F8;

    [FieldOffset(0x600)]
    public nint Unk_600;

    [FieldOffset(0x608)]
    public byte Unk_608;
}
