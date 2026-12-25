using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletState. Its size isn't known: the struct ends at the last field found. One phase of a bullet: waiting, flying or exploding</summary>
[GameClass("CS::CSBulletState", Vtable = 0x2C07470)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Param row of the bullet</summary>
    [FieldOffset(0x8)]
    [Source("rows read through it, such as Bullet.hitRadius and spreadTime")]
    public nint BulletParamRow;

    /// <summary>BulletParam ID of the row used in this state</summary>
    [FieldOffset(0x10)]
    [Source("3540B0 and 355270 look the BulletParam row up with it")]
    public int BulletId;

    /// <summary>Seconds until the size of the hitbox is set again</summary>
    [FieldOffset(0x18)]
    [Source("347EF0 counts it down from 1/6 s and then sets the hit size again (3632F0)")]
    public float RadiusUpdateTimer;

    /// <summary>Time spent in the state, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("34CA20 divides it by Bullet.spreadTime to grow the hit radius")]
    public float StateTime;
}
