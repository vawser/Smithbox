using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletState. One phase of a bullet: waiting, flying or exploding</summary>
[GameClass("NS_SPRJ::SprjBulletState", Vtable = 0x2A6DF30, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Param row of the bullet</summary>
    [FieldOffset(0x10)]
    [Source("rows read through it, such as Bullet.hitRadius and spreadTime in B0DC00")]
    public nint BulletParamRow;

    /// <summary>Seconds until the size of the hitbox is set again</summary>
    [FieldOffset(0x20)]
    [Source("B0DED0 counts it down from 1/6 s and then sets the hit size again (B20B70)")]
    public float RadiusUpdateTimer;

    /// <summary>Time spent in the state, in seconds</summary>
    [FieldOffset(0x24)]
    [Source("B10DC0 divides it by Bullet.spreadTime to grow the hit radius")]
    public float StateTime;

    /// <summary>The size of the hitbox was set at least once in this phase</summary>
    [FieldOffset(0x28)]
    [Source("B0DE30 clears it when the phase starts, B0DED0 sets it after the first change of the hit size")]
    public bool HasUpdatedRadius;
}
