using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjBulletIns</summary>
[GameClass("NS_SPRJ::SprjBulletIns", Vtable = 0x288B428, Size = 0xD00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD00)]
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

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    [FieldOffset(0x4D0)]
    public ulong Unk_4D0;

    [FieldOffset(0x4D8)]
    public uint Unk_4D8;

    [FieldOffset(0x4DC)]
    public uint Unk_4DC;

    [FieldOffset(0x4E4)]
    public uint Unk_4E4;

    [FieldOffset(0x4EC)]
    public uint Unk_4EC;

    [FieldOffset(0xAB0)]
    public byte Unk_AB0;

    [FieldOffset(0xAB4)]
    public float Unk_AB4;

    [FieldOffset(0xB48)]
    public ulong Unk_B48;

    [FieldOffset(0xB64)]
    public float Unk_B64;

    [FieldOffset(0xB68)]
    public float Unk_B68;

    [FieldOffset(0xB70)]
    public float Unk_B70;

    [FieldOffset(0xB7C)]
    public ulong Unk_B7C;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetingSystemOwner, whose own fields aren't traced</summary>
    [FieldOffset(0xB88)]
    public nint TargetingSystemOwner;

    [FieldOffset(0xBB8)]
    public SprjTargetingSystemBase TargetingSystemBase;

    [FieldOffset(0xC41)]
    public byte Unk_C41;

    [FieldOffset(0xC42)]
    public byte Unk_C42;

    [FieldOffset(0xC44)]
    public ulong Unk_C44;

    [FieldOffset(0xC50)]
    public SprjBulletState BulletState;

    [FieldOffset(0xC80)]
    public SprjBulletState BulletState_C80;

    [FieldOffset(0xCB0)]
    public SprjBulletState BulletState_CB0;

    [FieldOffset(0xCD8)]
    public SprjBulletIns* Unk_CD8;
}
