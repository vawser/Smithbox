using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODResourceMetaData</summary>
[GameClass("GXSR::GXSLODResourceMetaData", Vtable = 0x32661F8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXSLODResourceMetaData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether the capture angles have been set up.</summary>
    [FieldOffset(0x8)]
    [Source("3BAAD0 sets it at the end; 3BAF00 does nothing without it")]
    public bool IsReady;

    /// <summary>Which kind of billboard this describes: 0 turns to the camera, 1 is a cross, 2 is a stand-in shape, 3 is none.</summary>
    [FieldOffset(0xC)]
    [Source("argument of constructor 3BA820; 2EE000 gives 1 for the cross kind; 3BB2C0 rejects 3")]
    public int BillboardType;
}
