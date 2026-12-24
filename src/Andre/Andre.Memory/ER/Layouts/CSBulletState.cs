using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletState. Its size isn't known: the struct ends at the last field found. One phase of a bullet: waiting, flying or exploding</summary>
[GameClass("CS::CSBulletState", Vtable = 0x2A2A428)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Param row of the bullet</summary>
    [FieldOffset(0x8)]
    [Source("rows read through it, such as Bullet.hitRadius and spreadTime")]
    public nint BulletParamRow;

    /// <summary>Time spent in the state, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("397AC0 divides it by Bullet.spreadTime to grow the hit radius")]
    public float StateTime;
}
