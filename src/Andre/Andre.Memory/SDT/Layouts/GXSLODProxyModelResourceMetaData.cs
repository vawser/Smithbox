using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODProxyModelResourceMetaData</summary>
[GameClass("GXSR::GXSLODProxyModelResourceMetaData", Vtable = 0x3266348, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct GXSLODProxyModelResourceMetaData
{
    [FieldOffset(0x0)]
    public GXSLODBillboardResourceMetaDataBase Base;
}
