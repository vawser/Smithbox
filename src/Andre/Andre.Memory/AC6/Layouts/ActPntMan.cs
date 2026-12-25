using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ActPntManImp. Every lock-on point in the world</summary>
[GameClass("CS::ActPntManImp", Vtable = 0x38D4A98, Size = 0x2440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2440)]
public unsafe struct ActPntMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First lock-on point in use</summary>
    [FieldOffset(0x10)]
    [Source("functions C33CC0 and C2B110 walk the points from here")]
    public LockOnPoint* FirstPoint;

    /// <summary>Last lock-on point in use</summary>
    [FieldOffset(0x18)]
    [Source("function C2AF00 appends new points here")]
    public LockOnPoint* LastPoint;

    /// <summary>First unused lock-on point of the pool</summary>
    [FieldOffset(0x20)]
    [Source("function C2AF00 takes one, C2B110 puts one back")]
    public LockOnPoint* FirstFreePoint;

    /// <summary>First of the 64 lock-on points of the pool</summary>
    [FieldOffset(0x30)]
    [Source("constructor C2ABB0 builds 64 points of 90h bytes here and links them into FirstFreePoint")]
    public LockOnPoint PointPool;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2430)]
    public ulong Unk_2430;

    /// <summary>Draws a small sphere on every lock-on point</summary>
    [FieldOffset(0x2438)]
    [Source("function C2B110 draws a sphere at each point when it is set")]
    public bool DebugDrawPoints;
}
