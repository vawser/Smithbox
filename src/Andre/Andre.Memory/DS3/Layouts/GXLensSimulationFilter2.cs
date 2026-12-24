using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXLensSimulationFilter2. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXLensSimulationFilter2", Vtable = 0x3D5E9C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct GXLensSimulationFilter2
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;
}
