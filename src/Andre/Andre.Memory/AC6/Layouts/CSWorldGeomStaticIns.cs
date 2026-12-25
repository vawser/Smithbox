using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldGeomStaticIns. An asset that cannot move or break</summary>
[GameClass("CS::CSWorldGeomStaticIns", Vtable = 0x38C80F0, Size = 0x590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x590)]
public unsafe struct CSWorldGeomStaticIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Collision of the asset; null when it has none of its own.</summary>
    [FieldOffset(0x580)]
    [Source("BFA6C0 makes it with C05DF0 when the asset's collision counts as map collision")]
    public CSWorldGeomHitIns* Hit;

    /// <summary>The grass manager has made grass for the asset.</summary>
    [FieldOffset(0x588)]
    [Source("BFB3D0 stores the answer of the grass manager (13731F0), BFAF40 then updates the grass")]
    public bool HasGrass;
}
