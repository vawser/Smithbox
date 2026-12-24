using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::LockTgtManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One lock-on point in range of the player, with what this frame's scoring found out about it</summary>
[GameClass("CS::LockTgtManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x99)]
public unsafe struct LockOnCandidate
{
    /// <summary>Position of the lock-on point</summary>
    [FieldOffset(0x0)]
    [Source("function 757D20 copies LockOnPoint.Position")]
    public Vector4 Position;

    /// <summary>Distance from the player, in metres</summary>
    [FieldOffset(0x60)]
    [Source("function 757D20 stores the length of the vector from the eye point of the player")]
    public float PlayerDistance;

    /// <summary>Cosine of the angle between the player's facing and the point</summary>
    [FieldOffset(0x64)]
    [Source("function 757D20 stores the product of the direction to the point and the player's facing; the score uses it")]
    public float PlayerAngleCos;

    /// <summary>Distance from the camera, in metres</summary>
    [FieldOffset(0x68)]
    [Source("function 757D20 stores the length of the vector from the camera")]
    public float CameraDistance;

    /// <summary>Cosine of the angle between the camera's direction and the point</summary>
    [FieldOffset(0x6C)]
    [Source("function 757D20 stores the product of the direction from the camera and the camera's direction")]
    public float CameraAngleCos;

    /// <summary>Seconds until the next line-of-sight check</summary>
    [FieldOffset(0x70)]
    [Source("function 757D20 counts it down, casts a ray at 0 and adds VisibilityCheckInterval")]
    public float VisibilityCheckTimer;

    /// <summary>Seconds the point may still stay out of sight before a lock on it is lost</summary>
    [FieldOffset(0x74)]
    [Source("function 757D20 sets it to HiddenKeepTime while visible, counts it down otherwise")]
    public float HiddenTimer;

    /// <summary>Lock-on score of this frame; the highest wins</summary>
    [FieldOffset(0x78)]
    [Source("function 757D20 locks the candidate with the highest one")]
    public float Score;

    /// <summary>Handle of the character the point belongs to</summary>
    [FieldOffset(0x80)]
    [Source("function 757D20 copies the handle of the point's character, 7562B0 sets it to -1")]
    public ulong OwnerHandle;

    /// <summary>Next candidate; 0 at the end</summary>
    [FieldOffset(0x88)]
    [Source("function 757D20 walks the candidates through it")]
    public LockOnCandidate* Next;

    /// <summary>The lock-on point</summary>
    [FieldOffset(0x90)]
    [Source("function 757D20 stores the lock-on point it was made from")]
    public LockOnPoint* Point;

    /// <summary>
    /// Bit 4: IsInRange. In range this frame, or a lost target still within LockKeepTime (function 757D20 sets it from the range checks and scores only candidates that have it)<br/>
    /// Bit 5: IsLocked. This is the locked target (function 757D20 sets it on the best candidate, 75B2F0 moves it at a switch)<br/>
    /// Bit 6: IsHidden. Something is in the way between the camera and the point (function 757D20 sets it when the ray to the point is blocked)<br/>
    /// </summary>
    [FieldOffset(0x98)]
    public byte Flags_98;
    public readonly bool IsInRange => (Flags_98 >> 4 & 1) != 0;
    public readonly bool IsLocked => (Flags_98 >> 5 & 1) != 0;
    public readonly bool IsHidden => (Flags_98 >> 6 & 1) != 0;
}
