using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ActPntManImp. Every lock-on point in the world</summary>
[GameClass("CS::ActPntManImp", Vtable = 0x2A92038, Size = 0x2440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2440)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on point in use</summary>
    [FieldOffset(0x10)]
    [Source("function 717560 walks the points from here")]
    public LockOnPoint* FirstPoint;

    /// <summary>Last lock-on point in use</summary>
    [FieldOffset(0x18)]
    [Source("function 715630 appends new points here")]
    public LockOnPoint* LastPoint;

    /// <summary>First unused lock-on point of the pool</summary>
    [FieldOffset(0x20)]
    [Source("function 715630 takes one, 715810 puts one back")]
    public LockOnPoint* FirstFreePoint;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2430)]
    public ulong Unk_2430;

    /// <summary>Draws a small sphere on every lock-on point</summary>
    [FieldOffset(0x2438)]
    [Source("function 715810 draws a sphere at each point when it is set")]
    public bool DebugDrawPoints;
}
