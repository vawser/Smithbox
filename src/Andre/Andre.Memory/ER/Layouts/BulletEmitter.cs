using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSBulletManagerImp points to at 0x28. It has no vtable, so the game doesn't tell its name. Fires the bullets of one shot: Bullet.numShoot at a time, every Bullet.shootInterval seconds</summary>
[GameClass("CS::CSBulletManagerImp+28", Size = 0x9D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9D0)]
public unsafe struct BulletEmitter
{
    /// <summary>Number of the emitter; changes each time its place in the pool is used again</summary>
    [FieldOffset(0x0)]
    [Source("3A9970 and 3A5A20 search the emitters with it; 38F8A0 adds one to the upper half when it is freed")]
    public uint Handle;

    /// <summary>Handles of its bullets that still fly; the first LiveBulletCount are used</summary>
    [FieldOffset(0x8)]
    [Source("3930B0 stores the handle of each new bullet here, 38F8A0 fills it with -1")]
    public fixed ulong LiveBulletHandles[99];

    /// <summary>Bullets of this emitter that still fly, at most 98</summary>
    [FieldOffset(0x320)]
    [Source("3930B0 adds one for each bullet and makes no more once it reaches 98, 38FDC0 takes one off")]
    public uint LiveBulletCount;

    /// <summary>Bullets fired so far</summary>
    [FieldOffset(0x324)]
    [Source("3930B0 adds one for each bullet, 3907B0 hands it to the new bullet as its ShotNumber")]
    public int FiredBulletCount;

    /// <summary>The emitter is in use</summary>
    [FieldOffset(0x328)]
    [Source("38FE90 sets it, 38F8A0 clears it")]
    public bool IsActive;

    /// <summary>Still fires bullets; when off, the emitter only waits for its bullets to end</summary>
    [FieldOffset(0x329)]
    [Source("3900C0 fires only while it is set")]
    public bool IsFiring;

    /// <summary>The first round was fired; the rounds after it cost FP again</summary>
    [FieldOffset(0x32A)]
    [Source("3930B0 sets it after the first round, and takes FP for MagicId for each round from then on")]
    public bool HasFired;

    /// <summary>BulletParam ID of the bullets it fires</summary>
    [FieldOffset(0x334)]
    [Source("38FAB0 and 38FE90 look the Bullet row up with it")]
    public int BulletId;

    /// <summary>Dummy poly of the shooter the bullets start from</summary>
    [FieldOffset(0x338)]
    [Source("391860 looks for it on the shooter")]
    public int DummyPolyId;

    /// <summary>Handle of the character that fires</summary>
    [FieldOffset(0x340)]
    [Source("391860 and 390670 look the character up with it")]
    public ulong ShooterHandle;

    /// <summary>Magic row that is cast, or -1</summary>
    [FieldOffset(0x34C)]
    [Source("3930B0 hands it to 390670, which looks the Magic row up and takes FP for every round after the first")]
    public int MagicId;

    [FieldOffset(0x350)]
    public uint Unk_350;

    /// <summary>Not named yet. Seen: passed as xmm0 to 3E8D50.</summary>
    [FieldOffset(0x450)]
    public Vector4 Unk_450;

    /// <summary>What the bullets home in on, with the same values as CSBulletIns.TargetKind, and 6 for a point straight ahead</summary>
    [FieldOffset(0x470)]
    [Source("394920 works out the target's place by it; 392E80 turns 6 into 4 with a point Bullet.dist straight ahead")]
    public byte TargetKind;

    /// <summary>Character that is homed in on</summary>
    [FieldOffset(0x478)]
    [Source("3940F0 looks the character up with it")]
    public ulong TargetHandle;

    /// <summary>Not named yet. Seen: compared with 1.</summary>
    [FieldOffset(0x4C0)]
    public uint Unk_4C0;

    /// <summary>Stops firing after one round</summary>
    [FieldOffset(0x4C4)]
    [Source("3900C0 clears IsFiring at the end of the update when it is set")]
    public bool IsSingleRound;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C5)]
    public byte Unk_4C5;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C6)]
    public byte Unk_4C6;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C7)]
    public byte Unk_4C7;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x4C9)]
    public byte Unk_4C9;

    /// <summary>Not named yet. Seen: passed as xmm3 to 3F15F0.</summary>
    [FieldOffset(0x8FC)]
    public float Unk_8FC;

    /// <summary>Where the bullets start and which way they face when they don't follow a dummy poly</summary>
    [FieldOffset(0x900)]
    [Source("391860 returns it unless the shooter's dummy poly is looked up")]
    public Matrix4x4 LaunchTransform;

    /// <summary>ID that names the emitter in network messages, or -1</summary>
    [FieldOffset(0x940)]
    [Source("3A8550 finds the emitter of a network message with it")]
    public int SyncId;

    /// <summary>Seconds a target stays in the shared hit record</summary>
    [FieldOffset(0x960)]
    [Source("38FE90 fills it from Bullet.dmgHitRecordLifeTime when it is negative and makes SharedHitRecord with it")]
    public float HitRecordLifeTime;

    /// <summary>List of what was already hit, shared by all its bullets</summary>
    [FieldOffset(0x968)]
    [Source("38FE90 makes it with 51DF70 when Bullet.isUseSharedHitList is on or Bullet.attachEffectType is set")]
    public DmgHitRecord* SharedHitRecord;

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (UInt32); passed as rcx to 51CA70; tested for 0.</summary>
    [FieldOffset(0x970)]
    public ulong Unk_970;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x980)]
    public ulong Unk_980;

    /// <summary>Not named yet. Seen: set to BulletEmitter&lt;CS::CSBulletManagerImp+28&gt;+0 Handle; compared with -1.</summary>
    [FieldOffset(0x988)]
    public uint Unk_988;

    /// <summary>Seconds until the next round</summary>
    [FieldOffset(0x990)]
    [Source("3900C0 counts it down and adds Bullet.shootInterval")]
    public float NextRoundTimer;

    /// <summary>Next emitter in the list</summary>
    [FieldOffset(0x998)]
    [Source("3A8550 follows it")]
    public BulletEmitter* Next;

    [FieldOffset(0x9A0)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    /// <summary>Game camera</summary>
    [FieldOffset(0x9B8)]
    [Source("3A9840 copies it from the bullet manager each frame")]
    public nint Camera;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x9C0)]
    public ulong Unk_9C0;
}
