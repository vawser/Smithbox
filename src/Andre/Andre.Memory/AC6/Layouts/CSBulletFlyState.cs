using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBulletFlyState. Its size isn't known: the struct ends at the last field found. The flying phase of a bullet</summary>
[GameClass("CS::CSBulletFlyState")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct CSBulletFlyState
{
    /// <summary>Not named yet. Seen: points to an object: reads its +40 (Float32); tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Bullet.accelTime is applied when the phase starts</summary>
    [FieldOffset(0x30)]
    [Source("680A60 sets it from the row's acceleration time")]
    public bool UsesAccelDelay;

    /// <summary>The first update of the phase is over</summary>
    [FieldOffset(0x31)]
    [Source("680A60 clears it, 680B00 sets it in the first update")]
    public bool HasMoved;
}
