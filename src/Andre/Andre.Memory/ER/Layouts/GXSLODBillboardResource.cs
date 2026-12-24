using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardResource</summary>
[GameClass("GXSR::GXSLODBillboardResource", Vtable = 0x305C318, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSLODBillboardResource
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public GXSLODResourceMetaData GXSLODResourceMetaData;

    /// <summary>Points to a GXSR::GXSLODBillboardTexture</summary>
    [FieldOffset(0x130)]
    public nint GXSLODBillboardTexture;
}
