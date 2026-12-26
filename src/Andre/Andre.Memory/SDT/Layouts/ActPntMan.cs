using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ActPntManImp. Every lock-on point in the world</summary>
[GameClass("NS_SPRJ::ActPntManImp", Vtable = 0x2A1D048, Size = 0x2440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2440)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on point in use</summary>
    [FieldOffset(0x10)]
    [Source("9C5FE0 walks the points from here")]
    public LockOnPoint* FirstPoint;

    /// <summary>Last lock-on point in use</summary>
    [FieldOffset(0x18)]
    [Source("9C3520 appends new points here")]
    public LockOnPoint* LastPoint;

    /// <summary>First unused lock-on point of the pool of 64</summary>
    [FieldOffset(0x20)]
    [Source("9C3520 takes one, 9C3610 puts one back")]
    public LockOnPoint* FirstFreePoint;

    /// <summary>Draws every lock-on point</summary>
    [FieldOffset(0x2430)]
    [Source("debug menu text アクションポイントデバッグ表示が有効か; 9C3610 draws every point when set")]
    public bool DebugDrawPoints;
}
