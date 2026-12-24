using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXEnvironmentManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x3240030)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x860)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x38)]
    public GXEnvCbManager GXEnvCbManager;

    [FieldOffset(0xF0)]
    public GXEnvMapRegionManager GXEnvMapRegionManager;

    [FieldOffset(0x7E8)]
    public ulong Unk_7E8;

    [FieldOffset(0x7F0)]
    public ulong Unk_7F0;

    [FieldOffset(0x850)]
    public ulong Unk_850;

    [FieldOffset(0x858)]
    public ulong Unk_858;
}
