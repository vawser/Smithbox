using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One point the player can lock on to</summary>
[GameClass("CS::ActPntManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct LockOnPoint
{
    /// <summary>World position in metres</summary>
    [FieldOffset(0x0)]
    [Source("function 717560 measures distance and angle to it")]
    public Vector4 Position;

    /// <summary>Added to the lock-on score, so the point is picked before or after others; 0 by default</summary>
    [FieldOffset(0x70)]
    [Source("function 715EA0 adds it to the point's lock-on score; only the constructor 7150B0 was found to write it")]
    public float ScoreBonus;

    /// <summary>Metres added to the lock-on ranges for this point</summary>
    [FieldOffset(0x74)]
    [Source("function 717560 adds it to the lock-on ranges")]
    public byte RangeBonus;

    /// <summary>
    /// Bit 0: IsLockable. The point can be locked on to (function 717560 skips the point when it is off)<br/>
    /// Bit 3: NoNewLock. The point can't be newly locked on to (function 717560 leaves the point out of new candidates when it is on)<br/>
    /// Bit 4: UseNearRangeAlt. Uses the other near range of the lock-on manager (function 717560 uses LockTgtMan's NearRangeAlt instead of NearRange when it is on)<br/>
    /// </summary>
    [FieldOffset(0x75)]
    public byte Flags_75;
    public readonly bool IsLockable => (Flags_75 >> 0 & 1) != 0;
    public readonly bool NoNewLock => (Flags_75 >> 3 & 1) != 0;
    public readonly bool UseNearRangeAlt => (Flags_75 >> 4 & 1) != 0;

    /// <summary>Number of users that keep the point alive</summary>
    [FieldOffset(0x76)]
    [Source("function 715810 frees the point once nobody uses it")]
    public short UserCount;

    /// <summary>Handle of the character the point belongs to</summary>
    [FieldOffset(0x78)]
    [Source("function 7150B0 compares it with a character's handle")]
    public ulong OwnerHandle;

    /// <summary>Next lock-on point; 0 at the end</summary>
    [FieldOffset(0x80)]
    [Source("function 717560 walks the points through it")]
    public LockOnPoint* Next;
}
