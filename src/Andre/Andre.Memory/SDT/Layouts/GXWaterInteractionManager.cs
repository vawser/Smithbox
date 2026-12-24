using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXWaterInteractionManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x3244498)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint DLPlainLightMutex;

    [FieldOffset(0xA4)]
    public byte Unk_A4;

    [FieldOffset(0xB0)]
    public float Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
