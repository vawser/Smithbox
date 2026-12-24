using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXEnvironmentManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x3D1F6B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBE8)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public GXEnvCbManager GXEnvCbManager;

    [FieldOffset(0xF0)]
    public GXEnvMapRegionManager GXEnvMapRegionManager;

    [FieldOffset(0xBD0)]
    public DLNonCopyable DLNonCopyable;
}
