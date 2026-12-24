using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBulletManagerImp points to at 0x28. It has no vtable, so the game doesn't tell its name. Fires the bullets of one shot: Bullet.numShoot at a time, every Bullet.shootInterval seconds</summary>
[GameClass("CS::CSBulletManagerImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x598)]
public unsafe struct BulletEmitter
{
    /// <summary>Number of the emitter; changes each time its place in the pool is used again</summary>
    [FieldOffset(0x0)]
    [Source("functions 361890 and 35DA70 search the emitters with it; 342590 adds one to the upper half when it is freed")]
    public uint Handle;

    /// <summary>Handles of its bullets that still fly; the first LiveBulletCount are used</summary>
    [FieldOffset(0x8)]
    [Source("function 347700 stores the handle of each new bullet here, 342590 fills it with -1")]
    public fixed ulong LiveBulletHandles[99];

    /// <summary>Bullets of this emitter that still fly, at most 98</summary>
    [FieldOffset(0x320)]
    [Source("function 347700 adds one for each bullet and makes no more once it reaches 98, 342FB0 takes one off")]
    public uint LiveBulletCount;

    /// <summary>Bullets fired so far</summary>
    [FieldOffset(0x324)]
    [Source("function 347700 adds one for each bullet, 343CB0 hands it to the new bullet as its ShotNumber")]
    public int FiredBulletCount;

    /// <summary>The emitter is in use</summary>
    [FieldOffset(0x328)]
    [Source("function 343080 sets it, 342590 clears it; 35CDA0 frees emitters without it")]
    public bool IsActive;

    /// <summary>Still fires bullets; when off, the emitter only waits for its bullets to end</summary>
    [FieldOffset(0x329)]
    [Source("function 343280 fires only while it is set, 343CB0's bullets live on without it")]
    public bool IsFiring;

    /// <summary>The first round was fired; the rounds after it cost FP again</summary>
    [FieldOffset(0x32A)]
    [Source("function 347700 sets it after the first round, and takes FP for MagicId for each round from then on")]
    public bool HasFired;

    /// <summary>BulletParam ID of the bullets it fires</summary>
    [FieldOffset(0x334)]
    [Source("functions 343080, 343280 and 347700 look the Bullet row up with it")]
    public int BulletId;

    /// <summary>Dummy poly of the shooter the bullets start from</summary>
    [FieldOffset(0x338)]
    [Source("function 345ED0 looks for it on the shooter")]
    public int DummyPolyId;

    /// <summary>Handle of the character that fires</summary>
    [FieldOffset(0x340)]
    [Source("functions 343280 and 347700 look the character up with it")]
    public ulong ShooterHandle;

    /// <summary>Magic row that is cast, or -1</summary>
    [FieldOffset(0x34C)]
    [Source("function 347700 looks the Magic row up with it to take FP for every round after the first; skipped when negative")]
    public int MagicId;

    [FieldOffset(0x350)]
    public uint Unk_350;

    [FieldOffset(0x454)]
    public Vector4 Unk_454;

    [FieldOffset(0x478)]
    public ulong Unk_478;

    [FieldOffset(0x480)]
    public ulong Unk_480;

    [FieldOffset(0x488)]
    public ulong Unk_488;

    [FieldOffset(0x490)]
    public byte Unk_490;

    /// <summary>Stops firing after one round</summary>
    [FieldOffset(0x494)]
    [Source("function 343280 clears IsFiring at the end of the update when it is set")]
    public bool IsSingleRound;

    [FieldOffset(0x495)]
    public byte Unk_495;

    [FieldOffset(0x496)]
    public byte Unk_496;

    [FieldOffset(0x499)]
    public byte Unk_499;

    [FieldOffset(0x4B4)]
    public float Unk_4B4;

    [FieldOffset(0x4C0)]
    public Vector4 Unk_4C0;

    [FieldOffset(0x4D0)]
    public Vector4 Unk_4D0;

    [FieldOffset(0x4E0)]
    public Vector4 Unk_4E0;

    [FieldOffset(0x4F0)]
    public Vector4 Unk_4F0;

    /// <summary>ID that names the emitter in network messages, or -1</summary>
    [FieldOffset(0x500)]
    [Source("functions 35FC70 and 361C70 find the emitter of a network message with it")]
    public int SyncId;

    /// <summary>Seconds a target stays in the shared hit record</summary>
    [FieldOffset(0x520)]
    [Source("function 343080 fills it from Bullet.dmgHitRecordLifeTime when it is negative and makes SharedHitRecord with it")]
    public float HitRecordLifeTime;

    /// <summary>List of what was already hit, shared by all its bullets</summary>
    [FieldOffset(0x528)]
    [Source("function 343080 makes it with 52EFD0 when Bullet.isUseSharedHitList is on or Bullet.attachEffectType is set")]
    public DmgHitRecord* SharedHitRecord;

    [FieldOffset(0x530)]
    public ulong Unk_530;

    [FieldOffset(0x540)]
    public ulong Unk_540;

    [FieldOffset(0x548)]
    public uint Unk_548;

    /// <summary>Seconds until the next round</summary>
    [FieldOffset(0x560)]
    [Source("function 343280 counts it down and adds Bullet.shootInterval")]
    public float NextRoundTimer;

    /// <summary>Next emitter in the list</summary>
    [FieldOffset(0x568)]
    [Source("functions 35CDA0 and 361890 follow it")]
    public BulletEmitter* Next;

    [FieldOffset(0x570)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    /// <summary>Game camera</summary>
    [FieldOffset(0x588)]
    [Source("function 35CDA0 copies it from the bullet manager each frame")]
    public nint Camera;

    [FieldOffset(0x590)]
    public ulong Unk_590;
}
