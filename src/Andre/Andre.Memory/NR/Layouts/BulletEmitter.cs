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

    /// <summary>Not named yet. Seen: passed as r8 to 6C5E80.</summary>
    [FieldOffset(0x350)]
    public uint Unk_350;

    /// <summary>Not named yet. Seen: passed as xmm0 to 3C7F40; passed as xmm0 to 6C2DD0.</summary>
    [FieldOffset(0x454)]
    public Vector4 Unk_454;

    /// <summary>Memory source of the targets</summary>
    [FieldOffset(0x470)]
    [Source("first member of the list 342590 shortens to one entry")]
    public nint TargetsAllocator;

    /// <summary>First of the targets of the shot, one or more; each has the kind, the character, the lock-on point and a place</summary>
    [FieldOffset(0x478)]
    [Source("342590 resets the entries of the list from here on, 344150 picks one of them")]
    public nint TargetsBegin;

    /// <summary>End of the targets of the shot</summary>
    [FieldOffset(0x480)]
    [Source("342590 moves it back when it empties the list")]
    public nint TargetsEnd;

    /// <summary>End of the memory reserved for the targets</summary>
    [FieldOffset(0x488)]
    [Source("342590 works out from it how many entries fit")]
    public nint TargetsCapacityEnd;

    [FieldOffset(0x490)]
    public byte Unk_490;

    /// <summary>Stops firing after one round</summary>
    [FieldOffset(0x494)]
    [Source("function 343280 clears IsFiring at the end of the update when it is set")]
    public bool IsSingleRound;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x495)]
    public byte Unk_495;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x496)]
    public byte Unk_496;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x499)]
    public byte Unk_499;

    /// <summary>Not named yet. Seen: passed as xmm3 to 3D15B0.</summary>
    [FieldOffset(0x4B4)]
    public float Unk_4B4;

    /// <summary>Where the bullets start and which way they face when they don't follow a dummy poly</summary>
    [FieldOffset(0x4C0)]
    [Source("345ED0 returns the four rows unless the shooter's dummy poly is looked up")]
    public Matrix4x4 LaunchTransform;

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

    /// <summary>Not named yet. Seen: points to an object: reads its +28 (UInt32); passed as rcx to 52DBF0; tested for 0.</summary>
    [FieldOffset(0x530)]
    public ulong Unk_530;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x540)]
    public ulong Unk_540;

    /// <summary>Not named yet. Seen: set to BulletEmitter&lt;CS::CSBulletManagerImp+28&gt;+0 Handle; compared with -1.</summary>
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

    /// <summary>State of the random number generator of the shot</summary>
    [FieldOffset(0x578)]
    [Source("341B20 and 343080 set up the random number generator here, as they do for CSRand")]
    public nint RandomState;

    /// <summary>Game camera</summary>
    [FieldOffset(0x588)]
    [Source("function 35CDA0 copies it from the bullet manager each frame")]
    public nint Camera;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x590)]
    public ulong Unk_590;
}
