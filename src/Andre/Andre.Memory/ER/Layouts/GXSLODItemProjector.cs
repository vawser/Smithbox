using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODItemProjector</summary>
[GameClass("GXSR::GXSLODItemProjector", Vtable = 0x305C5E0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXSLODItemProjector
{
    [FieldOffset(0x0)]
    public nint Vtable;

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
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    [FieldOffset(0x48)]
    public GXSLODBillboardTexParamUpdater* GXSLODBillboardTexParamUpdater;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
