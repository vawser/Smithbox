using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODResourceMetaData</summary>
[GameClass("GXSR::GXSLODResourceMetaData", Vtable = 0x3F90210, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXSLODResourceMetaData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether the capture angles have been set up.</summary>
    [FieldOffset(0x8)]
    [Source("254C7C0 sets it at the end; 254C0A0 does nothing without it")]
    public bool IsReady;

    /// <summary>Which kind of billboard this describes: 0 look camera, 1 and 2 cross, 8 none yet.</summary>
    [FieldOffset(0xC)]
    [Source("constructor argument: 0 from the look-camera class (256AD30), 1 or 2 from the cross class (256CDE0, 256CEC0), 8 from an empty resource (254E400), which 254C8E0 rejects")]
    public int BillboardType;
}
