using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSLODProxyTexProjectionOperator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODProxyTexProjectionOperator")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD01C)]
public unsafe struct GXSLODProxyTexProjectionOperator
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0xCC00)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    [FieldOffset(0xCC50)]
    public GXSLODBillboardResource* GXSLODBillboardResource_CC50;

    [FieldOffset(0xCFCC)]
    public byte Unk_CFCC;

    [FieldOffset(0xD018)]
    public uint Unk_D018;
}
