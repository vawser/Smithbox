using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletFlyState. The flying phase of a bullet</summary>
[GameClass("NS_SPRJ::SprjBulletFlyState", Vtable = 0x2A6E048, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSBulletFlyState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>Bullet.accelTime is applied when the phase starts</summary>
    [FieldOffset(0x30)]
    [Source("B0DE30 fills AccelDelayLeft from Bullet.accelTime only when it is set")]
    public bool UsesAccelDelay;

    /// <summary>The first update of the phase is over</summary>
    [FieldOffset(0x31)]
    [Source("B0DE30 clears it, B0DED0 sets it in the first update and steers and accelerates only from the second on")]
    public bool HasMoved;
}
