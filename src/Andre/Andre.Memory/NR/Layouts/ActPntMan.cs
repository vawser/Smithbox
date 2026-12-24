using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ActPntManImp. Its size isn't known: the struct ends at the last field found. Every lock-on point in the world</summary>
[GameClass("CS::ActPntManImp", Vtable = 0x2C36560)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2439)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on point in use</summary>
    [FieldOffset(0x10)]
    [Source("function 757D20 walks the points from here")]
    public LockOnPoint* FirstPoint;

    /// <summary>Last lock-on point in use</summary>
    [FieldOffset(0x18)]
    [Source("functions 7558C0 and 755B30 keep it at the end of the list")]
    public LockOnPoint* LastPoint;

    /// <summary>First unused lock-on point of the pool</summary>
    [FieldOffset(0x20)]
    [Source("function 7558C0 takes one, 755B30 puts one back")]
    public LockOnPoint* FirstFreePoint;

    /// <summary>Draws a small sphere on every lock-on point</summary>
    [FieldOffset(0x2438)]
    [Source("function 755B30 draws a sphere at each point when it is set")]
    public bool DebugDrawPoints;
}
