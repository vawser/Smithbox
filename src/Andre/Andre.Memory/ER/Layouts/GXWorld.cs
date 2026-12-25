using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWorld</summary>
[GameClass("GXSR::GXWorld", Vtable = 0x2F1D6D8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXWorld
{
    [FieldOffset(0x0)]
    public GXSgWorld Base;

    [FieldOffset(0x30)]
    public GXDecalManager* GXDecalManager;

    /// <summary>The world as the ray tracing hardware sees it.</summary>
    [FieldOffset(0x38)]
    [Source("1A83140 creates it and calls 1AB13B0, which makes a buffer named TLAS Buffer")]
    public GXWorld_38* RayTracingScene;
}
