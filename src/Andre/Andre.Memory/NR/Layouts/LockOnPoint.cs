using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name. One point the player can lock on to</summary>
[GameClass("CS::ActPntManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct LockOnPoint
{
    /// <summary>World position in metres</summary>
    [FieldOffset(0x0)]
    [Source("function 757D20 measures distance and angle to it; 4B5C10 writes the place of dummy poly 220 and up")]
    public Vector4 Position;

    /// <summary>World position the camera looks at while this point is locked</summary>
    [FieldOffset(0x10)]
    [Source("function 4B5C10 writes the place of a second dummy poly here, or Position when there is none; the lock-on camera reads it through 756030")]
    public Vector4 CameraPosition;

    /// <summary>Added to the lock-on score, so the point is picked before or after others</summary>
    [FieldOffset(0x70)]
    [Source("function 4B5C10 copies it from NpcParam.lockScoreOffset, 7560D0 hands it to the score in 757D20")]
    public float ScoreBonus;

    /// <summary>Metres added to the lock-on ranges for this point; for a camera push-out point the radius of its region</summary>
    [FieldOffset(0x74)]
    [Source("function 4B5C10 copies it from NpcParam.lockDist, or from NpcParam.pushOutCamRegionRadius for dummy poly 228")]
    public byte RangeBonus;

    /// <summary>
    /// Bit 0: IsLockable. The point can be locked on to (function 757D20 skips the point when it is off)<br/>
    /// Bit 1: IsOverlapCameraPoint. The point is the one named by NpcParam.overlapCameraDmypolyId (function 4B5C10 sets it when the point's dummy poly is NpcParam.overlapCameraDmypolyId; handed to the lock-on camera)<br/>
    /// Bit 2: IsCameraPushOutPoint. The point marks a region that pushes the camera out, not a target (function 4B5C10 sets it on the point of dummy poly 228, whose radius is NpcParam.pushOutCamRegionRadius)<br/>
    /// Bit 3: NoNewLock. The point can't be newly locked on to (function 757D20 leaves the point out of new candidates when it is on)<br/>
    /// Bit 4: UseNearRangeAlt. Uses the other near range of the lock-on manager (function 757D20 uses LockTgtMan's NearRangeAlt instead of NearRange when it is on)<br/>
    /// Bit 5: IsScratchedPart. A weakened part (ScratchedPartsParam) is at this point (function 4B5C10 sets it when CSChrScratchedPartsModule has a part for the point's dummy poly; 757D20 then lists it in LockTgtMan.ScratchedPartsBegin)<br/>
    /// Bit 6: IsPartOnlyPoint. The point exists only for a weakened part, so the lock-on doesn't pick it (function 4B5C10 sets it on the points made for weakened parts; 757D20 leaves those out of the candidates)<br/>
    /// Bit 7: IsMainPoint. The character's first lock-on point, dummy poly 220 (function 4B5C10 sets it for dummy poly 220)<br/>
    /// </summary>
    [FieldOffset(0x75)]
    public byte Flags_75;
    public readonly bool IsLockable => (Flags_75 >> 0 & 1) != 0;
    public readonly bool IsOverlapCameraPoint => (Flags_75 >> 1 & 1) != 0;
    public readonly bool IsCameraPushOutPoint => (Flags_75 >> 2 & 1) != 0;
    public readonly bool NoNewLock => (Flags_75 >> 3 & 1) != 0;
    public readonly bool UseNearRangeAlt => (Flags_75 >> 4 & 1) != 0;
    public readonly bool IsScratchedPart => (Flags_75 >> 5 & 1) != 0;
    public readonly bool IsPartOnlyPoint => (Flags_75 >> 6 & 1) != 0;
    public readonly bool IsMainPoint => (Flags_75 >> 7 & 1) != 0;

    /// <summary>ScratchedPartsParam.partIndex of the weakened part here</summary>
    [FieldOffset(0x76)]
    [Source("function 4B5C10 copies it from the part when IsScratchedPart is set, else 0")]
    public byte ScratchedPartIndex;

    /// <summary>Number of the point on its character: 0 is dummy poly 220, 1 is 221 and so on</summary>
    [FieldOffset(0x77)]
    [Source("function 4B5C10 stores the dummy poly ID minus 220")]
    public byte PointIndex;

    /// <summary>Number of users that keep the point alive</summary>
    [FieldOffset(0x78)]
    [Source("function 755B30 frees the point once nobody uses it")]
    public int UserCount;

    /// <summary>Handle of the character the point belongs to</summary>
    [FieldOffset(0x80)]
    [Source("function 7551A0 looks the character up with it")]
    public ulong OwnerHandle;

    /// <summary>Next lock-on point; 0 at the end</summary>
    [FieldOffset(0x88)]
    [Source("function 757D20 walks the points through it")]
    public LockOnPoint* Next;
}
