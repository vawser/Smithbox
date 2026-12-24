using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardResourceMetaDataBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardResourceMetaDataBase", Vtable = 0x305C1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GXSLODBillboardResourceMetaDataBase
{
    [FieldOffset(0x0)]
    public GXSLODResourceMetaData Base;
}
