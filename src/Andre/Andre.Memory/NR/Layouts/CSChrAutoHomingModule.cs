using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAutoHomingModule</summary>
[GameClass("CS::CSChrAutoHomingModule", Vtable = 0x2C0CB88, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSChrAutoHomingModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>How far a melee target may be above a point 1.5 m over the character's position, in metres.</summary>
    [FieldOffset(0x10)]
    [Source("function 3F4E40 sets it from LockCamParam closeMaxHeight; 3F49E0 compares the height difference with it")]
    public float MeleeMaxHeight;

    /// <summary>How far a melee target may be below a point 1.5 m over the character's position, in metres.</summary>
    [FieldOffset(0x14)]
    [Source("function 3F4E40 sets it from LockCamParam closeMinHeight; 3F49E0 compares the negative of it with the height difference")]
    public float MeleeMinHeight;

    /// <summary>Largest angle from the character's front to a melee target, in degrees.</summary>
    [FieldOffset(0x18)]
    [Source("function 3F4E40 sets it from LockCamParam closeAngRange; 3F2A70 turns it to radians")]
    public float MeleeAngleRange;

    /// <summary>Largest angle from the character's front to a bullet target, in degrees.</summary>
    [FieldOffset(0x1C)]
    [Source("function 3F4E40 sets it from LockCamParam bulletAngRange; 3F4F10 turns it to radians and compares it with the angle between the character's front (3CE840) and the point")]
    public float BulletAngleRange;

    /// <summary>Distance in metres up to which melee attacks find a target.</summary>
    [FieldOffset(0x20)]
    [Source("function 3F4E40 sets it from LockCamParam closeMaxRadius; 3F49E0 adds the RangeBonus of the point")]
    public float MeleeMaxDistance;

    /// <summary>Melee target distance in metres for dark places.</summary>
    [FieldOffset(0x24)]
    [Source("function 3F4E40 sets it from LockCamParam closeMaxRadius_forD")]
    public float MeleeMaxDistanceDark;

    /// <summary>Melee target distance in metres for pitch-dark places.</summary>
    [FieldOffset(0x28)]
    [Source("function 3F4E40 sets it from LockCamParam closeMaxRadius_forPD")]
    public float MeleeMaxDistancePitchDark;

    /// <summary>Distance in metres up to which lock-on points are collected as homing targets.</summary>
    [FieldOffset(0x2C)]
    [Source("function 3F2910 adds LockOnPoint RangeBonus to it and compares it with the distance to the point")]
    public float SearchDistance;

    /// <summary>Bullet target distance in metres for dark places.</summary>
    [FieldOffset(0x30)]
    [Source("function 3F4E40 sets it from LockCamParam bulletMaxRadius_forD")]
    public float SearchDistanceDark;

    /// <summary>Bullet target distance in metres for pitch-dark places.</summary>
    [FieldOffset(0x34)]
    [Source("function 3F4E40 sets it from LockCamParam bulletMaxRadius_forPD")]
    public float SearchDistancePitchDark;

    /// <summary>Lock-on point that melee attacks turn to without a lock-on; 0 if there is none.</summary>
    [FieldOffset(0x38)]
    [Source("function 3F4920 gives out its position to PadManipulator; the debug draw 3F2A70 labels it \"自動近接ターゲット\"")]
    public LockOnPoint* MeleeTargetPoint;

    /// <summary>Allocator of the BulletTargets list.</summary>
    [FieldOffset(0x40)]
    [Source("DLVector: allocator at the start")]
    public nint BulletTargetsAllocator;

    /// <summary>First of the lock-on points that bullets may home in on.</summary>
    [FieldOffset(0x48)]
    [Source("DLVector of pointers: 3F2910 adds points in reach, 3F4F10 goes through them")]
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
    [Source("the lock-on manager's 757D20 copies its camera here; 3F4F10 takes front, position and field of view from it")]
    public CSCam* Camera;

    /// <summary>Debug: draws the melee range and target.</summary>
    [FieldOffset(0x68)]
    [Source("function 3F2A70 draws the melee range and target only while it is set")]
    public bool ShowMeleeRange;

    /// <summary>Debug: draws the bullet range and target.</summary>
    [FieldOffset(0x69)]
    [Source("function 3F2A70 draws the bullet range and target only while it is set")]
    public bool ShowBulletRange;

    /// <summary>Debug: the ranges are no longer taken from LockCamParam.</summary>
    [FieldOffset(0x6A)]
    [Source("function 3F4E40 skips reading LockCamParam while it is set")]
    public bool IsParamUpdateStopped;

    /// <summary>Lock-on point last chosen for a bullet or spell.</summary>
    [FieldOffset(0x70)]
    [Source("function 3F4EF0 stores the point chosen by 3F4F10 here; the debug draw 3F2A70 labels it \"自動弾丸ターゲット\"")]
    public LockOnPoint* BulletTargetPoint;

    /// <summary>How the bullet target is chosen: by score or by distance.</summary>
    [FieldOffset(0x78)]
    [Source("function 3F4F10 takes the point with the highest score while it is set, else the nearest one; starts as true")]
    public bool ChoosesByScore;

    /// <summary>Allocator of the TargetScores list.</summary>
    [FieldOffset(0x80)]
    [Source("DLVector: allocator at the start")]
    public nint TargetScoresAllocator;

    /// <summary>Debug: scores of the points looked at for the last bullet, each a pointer and a float.</summary>
    [FieldOffset(0x88)]
    [Source("DLVector of 16-byte entries: 3F4F10 adds each point with its score, 3F2A70 prints them as \"スコア\"")]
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
    [Source("function 3F4F10 fills TargetScores and 3F2A70 prints them only while it is set")]
    public bool RecordsScores;
}
