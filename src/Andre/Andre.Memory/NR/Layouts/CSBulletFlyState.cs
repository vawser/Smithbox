using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletFlyState. The flying phase of a bullet</summary>
[GameClass("CS::CSBulletFlyState", Vtable = 0x2C07538, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletFlyState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>The size of the hitbox was set at least once in this phase</summary>
    [FieldOffset(0x20)]
    [Source("347E50 clears it when the phase starts, 347EF0 sets it after the first change of the hit size")]
    public bool HasUpdatedRadius;

    /// <summary>Bullet.accelTime is applied when the phase starts</summary>
    [FieldOffset(0x28)]
    [Source("347E50 skips the acceleration delay when it is not set")]
    public bool UsesAccelDelay;

    /// <summary>The first update of the phase is over</summary>
    [FieldOffset(0x29)]
    [Source("347E50 clears it, 347EF0 sets it in the first update and steers and accelerates only from the second on")]
    public bool HasMoved;
}
