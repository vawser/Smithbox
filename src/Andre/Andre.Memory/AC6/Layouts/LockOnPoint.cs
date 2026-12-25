using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One point the player can lock on to</summary>
[GameClass("CS::ActPntManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LockOnPoint
{
    /// <summary>World position in metres</summary>
    [FieldOffset(0x0)]
    [Source("C33CC0 measures distance and angle to it")]
    public Vector4 Position;

    /// <summary>Lock-on range of this point in metres; 0 uses the normal range</summary>
    [FieldOffset(0x70)]
    [Source("C33CC0 uses it in place of the manager's range when it is above 0.001")]
    public float LockRange;

    /// <summary>Metres added to the lock-on ranges for this point</summary>
    [FieldOffset(0x74)]
    [Source("C33CC0 adds it to the lock-on ranges; 69D4A0 sets 5 for a bullet's point")]
    public byte RangeBonus;

    /// <summary>Bit 0: IsLockable. The point can be locked on to (C33CC0 skips the point when it is off)</summary>
    [FieldOffset(0x75)]
    public byte Flags_75;
    public readonly bool IsLockable => (Flags_75 >> 0 & 1) != 0;

    /// <summary>
    /// Bit 0: IsForcedTarget. The point is picked before all others (C33CC0 takes a point with it before the one with the best score and sets IsTargetForced; nothing found sets it)<br/>
    /// Bit 1: IsScannable. A scan can find the owner of the point (8EB350 leaves out the points without it when it collects what a scan finds)<br/>
    /// </summary>
    [FieldOffset(0x76)]
    public byte Flags_76;
    public readonly bool IsForcedTarget => (Flags_76 >> 0 & 1) != 0;
    public readonly bool IsScannable => (Flags_76 >> 1 & 1) != 0;

    /// <summary>Number of users that keep the point alive</summary>
    [FieldOffset(0x78)]
    [Source("C2B110 frees the point once it is 0")]
    public int UserCount;

    /// <summary>Handle of the character or bullet the point belongs to</summary>
    [FieldOffset(0x80)]
    [Source("C2A9B0 resolves it to the character or bullet, C33CC0 compares it")]
    public ulong OwnerHandle;

    /// <summary>Next lock-on point; 0 at the end</summary>
    [FieldOffset(0x88)]
    [Source("C2AF00, C2B110 and C33CC0 walk the points through it")]
    public LockOnPoint* Next;
}
