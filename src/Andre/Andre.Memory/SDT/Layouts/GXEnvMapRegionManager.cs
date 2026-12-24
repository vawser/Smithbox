using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXEnvMapRegionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x3242B68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x438)]
public unsafe struct GXEnvMapRegionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x290)]
    public ulong Unk_290;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x3D0)]
    public nint DLPlainSpinLock;

    [FieldOffset(0x400)]
    public ulong Unk_400;

    [FieldOffset(0x408)]
    public ulong Unk_408;

    [FieldOffset(0x410)]
    public ulong Unk_410;

    [FieldOffset(0x418)]
    public ulong Unk_418;

    [FieldOffset(0x420)]
    public ulong Unk_420;

    [FieldOffset(0x428)]
    public ulong Unk_428;

    [FieldOffset(0x430)]
    public ulong Unk_430;
}
