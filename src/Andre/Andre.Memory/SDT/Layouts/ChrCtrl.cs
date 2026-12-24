using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrCtrl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::ChrCtrl", Vtable = 0x29D2210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x360)]
public unsafe struct ChrCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ChrCtrl_20* Unk_20;

    [FieldOffset(0x28)]
    public FrpgRagdollIns* RagdollIns;

    /// <summary>Points to a NS_SPRJ::CSChrCollisionListner</summary>
    [FieldOffset(0x30)]
    public nint ChrCollisionListner;

    /// <summary>Points to a NS_SPRJ::FrpgCollisionListner</summary>
    [FieldOffset(0x38)]
    public nint CollisionListner;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ActionCtrl* ActionCtrl;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>vtable of an embedded NS_SPRJ::CSChrHoverWarpCtrl, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint ChrHoverWarpCtrl;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public uint Unk_128;

    [FieldOffset(0x12C)]
    public uint Unk_12C;

    [FieldOffset(0x130)]
    public Vector4 Unk_130;

    [FieldOffset(0x140)]
    public Vector4 Unk_140;

    [FieldOffset(0x150)]
    public Vector4 Unk_150;

    [FieldOffset(0x190)]
    public byte Unk_190;

    [FieldOffset(0x194)]
    public uint Unk_194;

    [FieldOffset(0x198)]
    public uint Unk_198;

    [FieldOffset(0x1C4)]
    public uint Unk_1C4;

    [FieldOffset(0x1E0)]
    public Vector4 Unk_1E0;

    [FieldOffset(0x1F0)]
    public Vector4 Unk_1F0;

    [FieldOffset(0x210)]
    public Vector4 Unk_210;

    [FieldOffset(0x240)]
    public uint Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x2E0)]
    public Vector4 Unk_2E0;

    [FieldOffset(0x2F0)]
    public Vector4 Unk_2F0;

    [FieldOffset(0x308)]
    public uint Unk_308;

    [FieldOffset(0x32C)]
    public uint Unk_32C;

    [FieldOffset(0x334)]
    public float Unk_334;

    [FieldOffset(0x358)]
    public ulong Unk_358;
}
