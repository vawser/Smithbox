using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODItemProjector. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODItemProjector")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Points to a GXSR::GXSLODBillboardTexParamUpdater</summary>
    [FieldOffset(0x48)]
    public nint GXSLODBillboardTexParamUpdater;
}
