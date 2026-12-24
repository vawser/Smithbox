using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvironmentManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvironmentManager", Vtable = 0x2F1EFA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA40)]
public unsafe struct GXEnvironmentManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    public GXEnvCbManager GXEnvCbManager;

    [FieldOffset(0x130)]
    public GXEnvMapRegionManager GXEnvMapRegionManager;

    [FieldOffset(0x9D8)]
    public ulong Unk_9D8;

    [FieldOffset(0x9E0)]
    public ulong Unk_9E0;

    [FieldOffset(0xA30)]
    public ulong Unk_A30;

    [FieldOffset(0xA38)]
    public ulong Unk_A38;
}
