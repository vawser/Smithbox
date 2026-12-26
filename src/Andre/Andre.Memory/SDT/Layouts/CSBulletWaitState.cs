using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletWaitState. The waiting phase of a bullet</summary>
[GameClass("NS_SPRJ::SprjBulletWaitState", Vtable = 0x2A70688, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSBulletWaitState
{
    [FieldOffset(0x0)]
    public CSBulletState Base;

    /// <summary>Seconds the bullet still waits for its target from another player's game; starts at 2</summary>
    [FieldOffset(0x30)]
    [Source("B20690 sets it to 2 when the phase starts, B20850 counts it down")]
    public float SyncWaitTimer;
}
