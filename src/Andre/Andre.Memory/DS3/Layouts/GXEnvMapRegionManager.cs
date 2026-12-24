using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXEnvMapRegionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x3D42158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x768)]
public unsafe struct GXEnvMapRegionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public uint Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>vtable of an embedded GXSR::GXEnvMapRegionHandle, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint GXEnvMapRegionHandle;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x2A0)]
    public DLLifecycleAdapter_DLPlainSpinLock DLLifecycleAdapter_DLPlainSpinLock;
}
