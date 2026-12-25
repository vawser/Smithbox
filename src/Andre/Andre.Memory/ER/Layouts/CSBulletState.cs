using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletState. One phase of a bullet: waiting, flying or exploding</summary>
[GameClass("CS::CSBulletState", Vtable = 0x2A2A428, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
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
    [Source("39DCD0 looks the BulletParam row up with the one of the current state (D36CC0)")]
    public int BulletId;

    /// <summary>Seconds until the size of the hitbox is set again</summary>
    [FieldOffset(0x18)]
    [Source("3939E0 counts it down from 1/6 s and then sets the hit size again (3ABF40)")]
    public float RadiusUpdateTimer;

    /// <summary>Time spent in the state, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("397AC0 divides it by Bullet.spreadTime to grow the hit radius")]
    public float StateTime;

    /// <summary>The size of the hitbox was set at least once in this phase</summary>
    [FieldOffset(0x20)]
    [Source("393940 clears it when the phase starts, 3939E0 sets it after the first change of the hit size")]
    public bool HasUpdatedRadius;
}
