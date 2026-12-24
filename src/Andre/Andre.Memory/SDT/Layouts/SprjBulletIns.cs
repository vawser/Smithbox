using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletIns</summary>
[GameClass("NS_SPRJ::SprjBulletIns", Vtable = 0x2A6E8F0, Size = 0xD30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD30)]
public unsafe struct SprjBulletIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public uint Unk_4A8;

    [FieldOffset(0x4AC)]
    public uint Unk_4AC;

    [FieldOffset(0x4BC)]
    public uint Unk_4BC;

    [FieldOffset(0xAB0)]
    public byte Unk_AB0;

    [FieldOffset(0xB48)]
    public ulong Unk_B48;

    [FieldOffset(0xB64)]
    public float Unk_B64;

    [FieldOffset(0xB68)]
    public float Unk_B68;

    [FieldOffset(0xB70)]
    public float Unk_B70;

    [FieldOffset(0xB7C)]
    public float Unk_B7C;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetingSystemOwner, whose own fields aren't traced</summary>
    [FieldOffset(0xB88)]
    public nint TargetingSystemOwner;

    [FieldOffset(0xBB8)]
    public SprjTargetingSystemBase TargetingSystemBase;

    [FieldOffset(0xC64)]
    public uint Unk_C64;

    [FieldOffset(0xC6C)]
    public byte Unk_C6C;

    [FieldOffset(0xC6D)]
    public byte Unk_C6D;

    [FieldOffset(0xC70)]
    public ulong Unk_C70;

    [FieldOffset(0xC78)]
    public SprjBulletState BulletState;

    [FieldOffset(0xCB0)]
    public SprjBulletState BulletState_CB0;

    [FieldOffset(0xCE8)]
    public SprjBulletState BulletState_CE8;

    [FieldOffset(0xD18)]
    public SprjBulletIns* Unk_D18;

    [FieldOffset(0xD20)]
    public ulong Unk_D20;

    [FieldOffset(0xD28)]
    public ulong Unk_D28;
}
