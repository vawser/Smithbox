using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGeomStaticIns. An asset that cannot move or break</summary>
[GameClass("CS::CSWorldGeomStaticIns", Vtable = 0x2A8B9D0, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct CSWorldGeomStaticIns
{
    [FieldOffset(0x0)]
    public CSWorldGeomIns Base;

    /// <summary>Collision of the asset; null when it has none of its own.</summary>
    [FieldOffset(0x430)]
    [Source("6DCB40 makes it with 6E19E0 when the asset's collision counts as map collision")]
    public CSWorldGeomHitIns* Hit;
}
