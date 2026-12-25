using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGeomStaticIns. An asset that cannot move or break</summary>
[GameClass("CS::CSWorldGeomStaticIns", Vtable = 0x2C340D0, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct CSWorldGeomStaticIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Collision of the asset; null when it has none of its own.</summary>
    [FieldOffset(0x440)]
    [Source("717E60 makes it with 71D590 when the asset's collision counts as map collision")]
    public CSWorldGeomHitIns* Hit;
}
