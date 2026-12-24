using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSkySimulation. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSkySimulation", Vtable = 0x2F2B718)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSkySimulation
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public GXSkySimulation_20* Unk_20;
}
