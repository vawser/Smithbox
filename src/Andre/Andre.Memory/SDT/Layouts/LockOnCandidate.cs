using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::LockTgtManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One lock-on point in range of the player, with its score</summary>
[GameClass("NS_SPRJ::LockTgtManImp+10", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct LockOnCandidate
{
    /// <summary>World position the lock-on uses, in metres</summary>
    [FieldOffset(0x0)]
    [Source("9C5FE0 copies the point's position here, or its CameraPosition for a switch-only point")]
    public Vector4 Position;

    /// <summary>Distance from the player, in metres</summary>
    [FieldOffset(0x60)]
    [Source("9C5FE0 stores the length from the player's eye point to it")]
    public float PlayerDistance;

    /// <summary>Cosine of the angle between the player's facing and the target</summary>
    [FieldOffset(0x64)]
    [Source("9C5FE0 stores the cosine to the player's facing")]
    public float PlayerFacingCos;

    /// <summary>Distance from the camera, in metres</summary>
    [FieldOffset(0x68)]
    [Source("9C5FE0 stores the length from the camera to it")]
    public float CameraDistance;

    /// <summary>Cosine of the angle between the camera's direction and the target</summary>
    [FieldOffset(0x6C)]
    [Source("9C5FE0 stores the cosine to the camera's direction")]
    public float CameraFacingCos;

    /// <summary>Seconds until the next line-of-sight check</summary>
    [FieldOffset(0x70)]
    [Source("9C5FE0 counts it down and casts a ray at 0")]
    public float VisibilityCheckTimer;

    /// <summary>Seconds the target may still stay hidden before the lock is lost</summary>
    [FieldOffset(0x74)]
    [Source("9C5FE0 counts it down while the locked target is hidden, else sets it to HiddenKeepTime")]
    public float HiddenTimeLeft;

    /// <summary>Score of the candidate; the highest one is locked on to</summary>
    [FieldOffset(0x78)]
    [Source("9C5FE0 stores the result of 9C8180, picks the highest")]
    public float Score;

    /// <summary>Next candidate; 0 at the end</summary>
    [FieldOffset(0x80)]
    [Source("9C5FE0 walks the list through it")]
    public LockOnCandidate* Next;

    /// <summary>The lock-on point it stands for</summary>
    [FieldOffset(0x88)]
    [Source("9C5FE0 stores the point and adds one to its UserCount")]
    public LockOnPoint* LockOnPoint;

    /// <summary>
    /// Bit 0: IsAllocated. The entry was allocated beyond the pool (9C3890 sets it, the constructor of LockTgtMan clears it in the pool; 9C92A0 frees such an entry)<br/>
    /// Bit 1: IsFree. The entry is back in the pool (9C92A0 sets it, 9C9230 clears it)<br/>
    /// Bit 4: IsInRange. The candidate can be locked on to from here (9C5FE0 sets it from the range and cone checks)<br/>
    /// Bit 5: IsLockedOn. This is the locked target, or the one a lock-on would pick (9C5FE0 sets it on the candidate it picks, 9CA480 moves it on a switch)<br/>
    /// Bit 6: IsHidden. Out of sight (9C5FE0 sets it when the ray hits something or the target is too far away for the darkness)<br/>
    /// Bit 7: WasVisibilityChecked. The line of sight was checked in this frame (9C5FE0 clears it each frame and sets it with the ray cast)<br/>
    /// </summary>
    [FieldOffset(0x90)]
    public byte Flags_90;
    public readonly bool IsAllocated => (Flags_90 >> 0 & 1) != 0;
    public readonly bool IsFree => (Flags_90 >> 1 & 1) != 0;
    public readonly bool IsInRange => (Flags_90 >> 4 & 1) != 0;
    public readonly bool IsLockedOn => (Flags_90 >> 5 & 1) != 0;
    public readonly bool IsHidden => (Flags_90 >> 6 & 1) != 0;
    public readonly bool WasVisibilityChecked => (Flags_90 >> 7 & 1) != 0;
}
