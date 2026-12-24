using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrCtrl", Vtable = 0x27CB8B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ChrCtrl_18* Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Points to a NS_SPRJ::CSChrCollisionListner</summary>
    [FieldOffset(0x28)]
    public nint ChrCollisionListner;

    /// <summary>Points to a NS_SPRJ::FrpgCollisionListner</summary>
    [FieldOffset(0x30)]
    public nint CollisionListner;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ActionCtrl* ActionCtrl;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public uint Unk_118;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x120)]
    public float Unk_120;

    [FieldOffset(0x124)]
    public float Unk_124;

    [FieldOffset(0x128)]
    public float Unk_128;

    [FieldOffset(0x130)]
    public float Unk_130;

    [FieldOffset(0x134)]
    public float Unk_134;

    [FieldOffset(0x138)]
    public float Unk_138;

    [FieldOffset(0x13C)]
    public float Unk_13C;

    [FieldOffset(0x140)]
    public float Unk_140;

    [FieldOffset(0x144)]
    public float Unk_144;

    [FieldOffset(0x148)]
    public float Unk_148;

    [FieldOffset(0x186)]
    public ushort Unk_186;

    [FieldOffset(0x188)]
    public ushort Unk_188;

    [FieldOffset(0x1B0)]
    public uint Unk_1B0;

    [FieldOffset(0x1D0)]
    public Vector4 Unk_1D0;

    [FieldOffset(0x1E0)]
    public Vector4 Unk_1E0;

    [FieldOffset(0x200)]
    public Vector4 Unk_200;

    [FieldOffset(0x230)]
    public uint Unk_230;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x2C1)]
    public byte Unk_2C1;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2E4)]
    public uint Unk_2E4;

    [FieldOffset(0x2EC)]
    public float Unk_2EC;

    [FieldOffset(0x318)]
    public ulong Unk_318;
}
