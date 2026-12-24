using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXLensSimulationFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXLensSimulationFilter", Vtable = 0x3D5E168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct GXLensSimulationFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x170)]
    public ulong Unk_170;
}
