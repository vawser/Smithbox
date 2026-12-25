using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletFlyState. The flying phase of a bullet</summary>
[GameClass("CS::CSBulletFlyState", Vtable = 0x2A2A540, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSBulletFlyState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>Bullet.accelTime is applied when the phase starts</summary>
    [FieldOffset(0x28)]
    [Source("393940 fills AccelDelayLeft from Bullet.accelTime only when it is set; constructor 3938C0 sets it")]
    public bool UsesAccelDelay;

    /// <summary>The first update of the phase is over</summary>
    [FieldOffset(0x29)]
    [Source("393940 clears it, 3939E0 sets it in the first update and steers and accelerates only from the second on")]
    public bool HasMoved;
}
