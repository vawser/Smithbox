using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrAutoHomingModule. Targets that attacks and projectiles turn to without lock-on</summary>
[GameClass("NS_SPRJ::CSChrAutoHomingModule", Vtable = 0x2A73540, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrAutoHomingModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How far a melee target may be above the character, in metres.</summary>
    [FieldOffset(0x10)]
    [Source("B2E0E0 reads LockCamParam.closeMaxHeight; B2DDC0 compares")]
    public float MeleeMaxHeight;

    /// <summary>How far a melee target may be below the character, in metres.</summary>
    [FieldOffset(0x14)]
    [Source("B2E0E0 reads LockCamParam.closeMinHeight; B2DDC0 compares")]
    public float MeleeMinHeight;

    /// <summary>Largest angle to either side at which a melee target is taken, in degrees. It is measured from the direction the stick is pushed, or from the character's front.</summary>
    [FieldOffset(0x18)]
    [Source("B2E0E0 reads LockCamParam.closeAngRange; B2DDC0 compares the angle to the direction of the movement stick, or to the character's front when the stick isn't pushed")]
    public float MeleeAngleRange;

    /// <summary>Largest distance to a melee target, in metres.</summary>
    [FieldOffset(0x1C)]
    [Source("B2E0E0 reads LockCamParam.closeMaxRadius; B308A0 picks one of the three radii and adds the lock-on point's RangeBonus")]
    public float MeleeMaxRadius;

    /// <summary>The same under the special effect "forD".</summary>
    [FieldOffset(0x20)]
    [Source("B2E0E0 reads LockCamParam.closeMaxRadius_forD")]
    public float MeleeMaxRadiusForD;

    /// <summary>The same under the special effect "forPD".</summary>
    [FieldOffset(0x24)]
    [Source("B2E0E0 reads LockCamParam.closeMaxRadius_forPD")]
    public float MeleeMaxRadiusForPD;

    /// <summary>Largest angle from the character's front to a bullet target, in degrees along the ground. The target must be in the camera's view as well.</summary>
    [FieldOffset(0x28)]
    [Source("B2E0E0 reads LockCamParam.bulletAngRange; B2E150 measures the angle from the character's front (9EEB40)")]
    public float BulletAngleRange;

    /// <summary>Largest distance to a bullet target, in metres.</summary>
    [FieldOffset(0x2C)]
    [Source("B2E0E0 reads LockCamParam.bulletMaxRadius; B30820 picks one of the three radii and adds the lock-on point's RangeBonus")]
    public float BulletMaxRadius;

    /// <summary>The same under the special effect "forD".</summary>
    [FieldOffset(0x30)]
    [Source("B2E0E0 reads LockCamParam.bulletMaxRadius_forD")]
    public float BulletMaxRadiusForD;

    /// <summary>The same under the special effect "forPD".</summary>
    [FieldOffset(0x34)]
    [Source("B2E0E0 reads LockCamParam.bulletMaxRadius_forPD")]
    public float BulletMaxRadiusForPD;

    /// <summary>Lock-on point chosen for melee attacks; it starts with the position. Null for none.</summary>
    [FieldOffset(0x38)]
    [Source("HKS act 157 ClearAutoCaptureTarget clears it (B2D9D0); debug text \"自動近接ターゲット\" (B2E340)")]
    public nint MeleeTargetPoint;

    /// <summary>Allocator of the BulletTargets list.</summary>
    [FieldOffset(0x40)]
    [Source("DLVector: B2D750 frees the buffer with it")]
    public nint BulletTargetsAllocator;

    /// <summary>First of the lock-on points that bullets may home in on.</summary>
    [FieldOffset(0x48)]
    [Source("DLVector of pointers: B2D920 adds points in reach, B30920 goes through them")]
    public nint BulletTargetsBegin;

    /// <summary>Address after the last BulletTargets entry.</summary>
    [FieldOffset(0x50)]
    [Source("DLVector: end of the used entries")]
    public nint BulletTargetsEnd;

    /// <summary>Address after the last BulletTargets entry there is room for.</summary>
    [FieldOffset(0x58)]
    [Source("DLVector: end of the buffer")]
    public nint BulletTargetsCapacityEnd;

    /// <summary>Camera the bullet target is chosen with; without it no bullet target is looked for.</summary>
    [FieldOffset(0x60)]
    [Source("9C5FE0 stores its camera here; B2D920 adds no target without it")]
    public SprjCam* Camera;

    /// <summary>Debug: draws the melee range and target.</summary>
    [FieldOffset(0x68)]
    [Source("B2E340 draws the melee range and target only while it is set")]
    public bool ShowMeleeRange;

    /// <summary>Debug: draws the bullet range and target.</summary>
    [FieldOffset(0x69)]
    [Source("B2E340 draws the bullet range and target only while it is set")]
    public bool ShowBulletRange;

    /// <summary>Debug: the ranges are no longer taken from LockCamParam.</summary>
    [FieldOffset(0x6A)]
    [Source("B2E0E0 does nothing while it is set")]
    public bool IsParamUpdateStopped;

    /// <summary>Lock-on point last chosen for a projectile.</summary>
    [FieldOffset(0x70)]
    [Source("B2E130 stores the chosen point; the debug draw B2E340 labels it \"自動弾丸ターゲット\"")]
    public LockOnPoint* BulletTargetPoint;

    /// <summary>How the bullet target is chosen: by score or by distance.</summary>
    [FieldOffset(0x78)]
    [Source("B30920 takes the point with the highest score while it is set, else the nearest one")]
    public bool ChoosesByScore;

    /// <summary>Allocator of the TargetScores list.</summary>
    [FieldOffset(0x80)]
    [Source("DLVector: B2D750 frees the buffer with it")]
    public nint TargetScoresAllocator;

    /// <summary>Debug: scores of the points looked at for the last bullet, each a pointer and a float.</summary>
    [FieldOffset(0x88)]
    [Source("DLVector of 16-byte entries: B30920 adds each point with its score, B2E340 prints them as \"スコア\"")]
    public nint TargetScoresBegin;

    /// <summary>Address after the last TargetScores entry.</summary>
    [FieldOffset(0x90)]
    [Source("DLVector: end of the used entries")]
    public nint TargetScoresEnd;

    /// <summary>Address after the last TargetScores entry there is room for.</summary>
    [FieldOffset(0x98)]
    [Source("DLVector: end of the buffer")]
    public nint TargetScoresCapacityEnd;

    /// <summary>Debug: keeps and shows the scores of the bullet targets.</summary>
    [FieldOffset(0xA0)]
    [Source("B30920 fills TargetScores and B2E340 prints them only while it is set")]
    public bool RecordsScores;
}
