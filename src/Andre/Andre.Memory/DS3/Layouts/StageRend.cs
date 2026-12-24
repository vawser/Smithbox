using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::StageRend</summary>
[GameClass("NS_SPRJ::StageRend", Vtable = 0x297A2C0, Size = 0x590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x590)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x30)]
    public nint Unk_30;

    [FieldOffset(0x38)]
    public SprjPersCam* PersCam;

    [FieldOffset(0x40)]
    public SprjPersCam* PersCam_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Points to a GXSG::GXVisbTester</summary>
    [FieldOffset(0x58)]
    public nint GXVisbTester;

    [FieldOffset(0x60)]
    public GXViewVolume GXViewVolume;

    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4SceneDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x348)]
    public nint SceneDrawParam;

    [FieldOffset(0x4F0)]
    public nint Unk_4F0;

    [FieldOffset(0x4F8)]
    public byte Unk_4F8;

    [FieldOffset(0x4FC)]
    public float Unk_4FC;

    [FieldOffset(0x500)]
    public ulong Unk_500;

    [FieldOffset(0x508)]
    public ulong Unk_508;

    [FieldOffset(0x510)]
    public byte Unk_510;

    [FieldOffset(0x514)]
    public Vector4 Unk_514;

    [FieldOffset(0x524)]
    public Vector4 Unk_524;

    [FieldOffset(0x548)]
    public byte Unk_548;

    [FieldOffset(0x550)]
    public Vector4 Unk_550;

    [FieldOffset(0x560)]
    public nint Unk_560;

    /// <summary>Points to a NS_SPRJ::CSColorChecker</summary>
    [FieldOffset(0x568)]
    public nint ColorChecker;

    [FieldOffset(0x570)]
    public byte Unk_570;

    [FieldOffset(0x571)]
    public byte Unk_571;

    [FieldOffset(0x572)]
    public byte Unk_572;

    [FieldOffset(0x573)]
    public byte Unk_573;

    [FieldOffset(0x574)]
    public byte Unk_574;

    [FieldOffset(0x578)]
    public nint Unk_578;

    [FieldOffset(0x580)]
    public byte Unk_580;
}
