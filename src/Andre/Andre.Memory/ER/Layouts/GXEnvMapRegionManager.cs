using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvMapRegionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x2F1EB20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x650)]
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

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x3B0)]
    public ulong Unk_3B0;

    [FieldOffset(0x3B8)]
    public ulong Unk_3B8;

    [FieldOffset(0x3C0)]
    public ulong Unk_3C0;

    [FieldOffset(0x3C8)]
    public ulong Unk_3C8;

    [FieldOffset(0x3D0)]
    public ulong Unk_3D0;

    [FieldOffset(0x580)]
    public ulong Unk_580;

    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    [FieldOffset(0x618)]
    public ulong Unk_618;

    [FieldOffset(0x620)]
    public ulong Unk_620;

    [FieldOffset(0x628)]
    public ulong Unk_628;

    [FieldOffset(0x630)]
    public ulong Unk_630;

    [FieldOffset(0x638)]
    public ulong Unk_638;

    [FieldOffset(0x640)]
    public ulong Unk_640;

    [FieldOffset(0x648)]
    public ulong Unk_648;
}
