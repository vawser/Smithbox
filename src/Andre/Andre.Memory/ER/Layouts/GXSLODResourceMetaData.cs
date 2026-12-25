using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODResourceMetaData</summary>
[GameClass("GXSR::GXSLODResourceMetaData", Vtable = 0x305C1A0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXSLODResourceMetaData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether the capture angles have been set up.</summary>
    [FieldOffset(0x8)]
    [Source("1C705E0 sets it at the end; 1C6FE30 does nothing without it")]
    public bool IsReady;

    /// <summary>Which kind of billboard this describes.</summary>
    [FieldOffset(0xC)]
    [Source("constructor argument: 0 from the look-camera class, 2 from the cross class; 1C70700 rejects 8")]
    public int BillboardType;
}
