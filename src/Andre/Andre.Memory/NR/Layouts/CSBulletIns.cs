using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletIns. One live bullet</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x2C07680, Size = 0x630)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x630)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Current position</summary>
    [FieldOffset(0x10)]
    [Source("start position from the request, moved by 34F130")]
    public Vector4 Position;

    /// <summary>Current rotation</summary>
    [FieldOffset(0x20)]
    [Source("354AF0 builds it from the launch rows")]
    public Quaternion Orientation;

    /// <summary>Current velocity, in metres per second</summary>
    [FieldOffset(0x30)]
    [Source("34F130 adds it to the position")]
    public Vector4 Velocity;

    /// <summary>Velocity in the previous update</summary>
    [FieldOffset(0x40)]
    [Source("34F130 copies Velocity here before the step")]
    public Vector4 PreviousVelocity;

    /// <summary>ID that names the bullet in network messages when its emitter has none</summary>
    [FieldOffset(0x54)]
    [Source("same use as in ER, function 34A1A0")]
    public int SyncId;

    /// <summary>Which shot of the emitter this is</summary>
    [FieldOffset(0x58)]
    [Source("354AF0 takes it from the call and advances the random generator by it")]
    public int ShotNumber;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    /// <summary>Handle of the bullet's first attack in the damage manager</summary>
    [FieldOffset(0x60)]
    [Source("34A6F0 frees it with 539AC0, 350410 moves the attack with it")]
    public int AttackHandle;

    /// <summary>Handle of the bullet's second attack in the damage manager</summary>
    [FieldOffset(0x64)]
    [Source("34A6F0 frees it with 539AC0, 350410 moves the attack with it")]
    public int AttackEntryHandle;

    /// <summary>SFX that flies with the bullet</summary>
    [FieldOffset(0x68)]
    [Source("353CB0 stops it as HitSfxDeleteType says and drops the reference")]
    public nint Sfx;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>The states the bullet goes through, in order</summary>
    [FieldOffset(0x88)]
    [Source("34F130 indexes it as an int array with StateIndex")]
    public nint StateSequence;

    /// <summary>Position in the state sequence</summary>
    [FieldOffset(0x90)]
    [Source("index into StateSequence")]
    public int StateIndex;

    /// <summary>Current state: 1 waiting, 2 flying, 3 exploding, 4 ended</summary>
    [FieldOffset(0x94)]
    [Source("34F130 and 350FB0 switch on it")]
    public int State;

    /// <summary>BulletParam ID</summary>
    [FieldOffset(0xA4)]
    [Source("354AF0 looks the BulletParam row up with it")]
    public int BulletId;

    /// <summary>Dummy poly of the shooter the bullet started from</summary>
    [FieldOffset(0xA8)]
    [Source("354AF0 copies the emitter's launch block here (33E770); the emitter's 345ED0 looks for it on the shooter")]
    public int DummyPolyId;

    /// <summary>Handle of the character that fired it</summary>
    [FieldOffset(0xB0)]
    [Source("34DD20 resolves it to the shooter")]
    public ulong ShooterHandle;

    /// <summary>Magic row that was cast, or -1</summary>
    [FieldOffset(0xBC)]
    [Source("354AF0 copies the emitter's launch block here (33E770); the emitter's 347700 looks the Magic row up with it")]
    public int MagicId;

    /// <summary>EquipParamGoods ID of the item that fired it, or -1</summary>
    [FieldOffset(0xC4)]
    [Source("353590 looks up EquipParamGoods with it (isEstablishment), nothing happens when negative")]
    public int GoodsId;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x20B)]
    public byte Unk_20B;

    /// <summary>Uses the override speed</summary>
    [FieldOffset(0x218)]
    [Source("354AF0 takes OverrideSpeed instead of Bullet.initVellocity when set")]
    public bool IsSpeedOverridden;

    /// <summary>Launch speed used in place of the param value, in metres per second</summary>
    [FieldOffset(0x21C)]
    [Source("354AF0 uses it when IsSpeedOverridden is set")]
    public float OverrideSpeed;

    /// <summary>Launch speed set by the shot request, used when 0 or higher</summary>
    [FieldOffset(0x220)]
    [Source("354AF0 takes it over the others when it is 0 or more")]
    public float RequestedSpeed;

    /// <summary>Network ID of the emitter that fired it, or -1</summary>
    [FieldOffset(0x270)]
    [Source("same use as in ER, function 34EEE0")]
    public int EmitterSyncId;

    /// <summary>List of what was already hit, shared by the bullets of one shot</summary>
    [FieldOffset(0x298)]
    [Source("343080 makes it from Bullet.isUseSharedHitList and dmgHitRecordLifeTime, counted by reference")]
    public DmgHitRecord* SharedHitRecord;

    [FieldOffset(0x2B8)]
    public uint Unk_2B8;

    /// <summary>A bullet that looks for targets by itself isn't added to the count its shooter keeps of such bullets</summary>
    [FieldOffset(0x2BC)]
    [Source("34F130 calls virtual 540 of the shooter for a bullet with Bullet.autoSearchNPCThinkID only while it is off; for a player that is 669F10, which adds one to PlayerIns+65C")]
    public bool IsNotCountedForShooter;

    /// <summary>EquipParamGoods row whose bagcraft experience the player gets for a hit; -1 for none</summary>
    [FieldOffset(0x2C0)]
    [Source("34DD20 looks up this EquipParamGoods row when the bullet hits a target the player may hit, and hands its bagcraftCategory and bagcraftCategoryXp to the player's data")]
    public int BagcraftGoodsId;

    /// <summary>Distance flown so far, in metres</summary>
    [FieldOffset(0x2D0)]
    [Source("354AF0 clears it, compared with Bullet.dist")]
    public float TravelledDistance;

    /// <summary>Life left, in seconds; -1 is endless</summary>
    [FieldOffset(0x2D4)]
    [Source("34F130 counts it down from Bullet.life, -1 never ends")]
    public float RemainingLife;

    /// <summary>Life the bullet was given when RemainingLife was last set, in seconds</summary>
    [FieldOffset(0x2D8)]
    [Source("350DA0 stores the same value here and in RemainingLife, 34E800 does so for a value from the network; not counted down")]
    public float StartingLife;

    /// <summary>Time until acceleration starts, in seconds</summary>
    [FieldOffset(0x2DC)]
    [Source("347E50 sets it from Bullet.accelTime; 34FF00 counts it down and uses no acceleration while it is above 0")]
    public float AccelDelayLeft;

    /// <summary>Time until the next bullet of Bullet.intervalCreateBulletId, in seconds</summary>
    [FieldOffset(0x2E0)]
    [Source("reset between Bullet.intervalCreateTimeMin and Max")]
    public float IntervalSpawnTimer;

    /// <summary>Time since the bullet was fired, in seconds</summary>
    [FieldOffset(0x2E4)]
    [Source("34F130 adds the frame time")]
    public float Age;

    /// <summary>Child bullets it has fired</summary>
    [FieldOffset(0x2E8)]
    [Source("350FB0 adds one per child bullet")]
    public int SpawnedChildCount;

    /// <summary>Stands for the bullet in its own target search</summary>
    [FieldOffset(0x2F0)]
    [Source("constructor 34A1A0 builds CS::CSBulletTargetingSystemOwner here")]
    public CSBulletTargetingSystemOwner TargetingOwner;

    /// <summary>Finds the bullet's targets when Bullet.autoSearchNPCThinkID is set</summary>
    [FieldOffset(0x320)]
    [Source("constructor 34A1A0 builds it with TargetingOwner")]
    public CSTargetingSystemBase TargetingSystem;

    /// <summary>
    /// Bit 0: IsActive. The bullet is live (set when the bullet starts, cleared when it is freed)<br/>
    /// Bit 1: IsStateFinished. The current state is over (set by the state update, moves the sequence on)<br/>
    /// Bit 2: HasEnded. The bullet has hit something or run out of life, so further hits aren't handled (350F00 sets it on a hit, 355270 when the life is over; 3540B0 handles hits only while it is off)<br/>
    /// Bit 3: CanHome. Homing is still allowed; on for every bullet from the start, off once it came close enough to its target (constructor sets it, 34D290 steers only while it is set and clears it inside Bullet.hormingStopRange)<br/>
    /// Bit 4: IsSfxReleasePending. The flying SFX is to be let go of at the next update (34F130 lets go of Sfx when it is set, then clears it)<br/>
    /// Bit 5: HasMoved. The first update after the launch is over (354AF0 clears it, 34F130 sets it in the first update and skips the movement of that update)<br/>
    /// Bit 7: HasSpawnedHitBullet. The bullet that follows on a hit or at the end of life has been created (350F00 and 355270 set it when 350FB0 has created the chained bullet, so that it isn't created twice)<br/>
    /// </summary>
    [FieldOffset(0x580)]
    public byte Flags_580;
    public readonly bool IsActive => (Flags_580 >> 0 & 1) != 0;
    public readonly bool IsStateFinished => (Flags_580 >> 1 & 1) != 0;
    public readonly bool HasEnded => (Flags_580 >> 2 & 1) != 0;
    public readonly bool CanHome => (Flags_580 >> 3 & 1) != 0;
    public readonly bool IsSfxReleasePending => (Flags_580 >> 4 & 1) != 0;
    public readonly bool HasMoved => (Flags_580 >> 5 & 1) != 0;
    public readonly bool HasSpawnedHitBullet => (Flags_580 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSfxPassedToChild. Its SFX was handed to the child bullet (set in 350FB0 when Bullet.isInheritSfxToChild moves the SFX)<br/>
    /// Bit 1: HasReceivedTarget. Its target came from another player's game (set when a target change from the network is applied)<br/>
    /// Bit 2: IsDrawnToFlare. A flare has become its homing target (same use as in ER, function 34A1A0)<br/>
    /// </summary>
    [FieldOffset(0x581)]
    public byte Flags_581;
    public readonly bool IsSfxPassedToChild => (Flags_581 >> 0 & 1) != 0;
    public readonly bool HasReceivedTarget => (Flags_581 >> 1 & 1) != 0;
    public readonly bool IsDrawnToFlare => (Flags_581 >> 2 & 1) != 0;

    /// <summary>How the SFX goes away after a hit: Bullet.bulletSfxDeleteType_byHit, or -1</summary>
    [FieldOffset(0x583)]
    [Source("row +9E, Bullet.bulletSfxDeleteType_byHit; -1 none")]
    public sbyte HitSfxDeleteType;

    [FieldOffset(0x584)]
    public byte Unk_584;

    /// <summary>Handles state 1, waiting</summary>
    [FieldOffset(0x590)]
    [Source("354AF0 uses it for state 1; its functions are those of CS::CSBulletWaitState")]
    public CSBulletWaitState WaitState;

    /// <summary>Handles state 2, flying</summary>
    [FieldOffset(0x5C0)]
    [Source("constructor 34A1A0 builds CS::CSBulletFlyState here (347DF0), 354AF0 uses it for state 2")]
    public CSBulletFlyState FlyState;

    /// <summary>Handles state 3, exploding</summary>
    [FieldOffset(0x5F0)]
    [Source("constructor 34A1A0 builds CS::CSBulletExplosionState here, 354AF0 uses it for state 3")]
    public CSBulletExplosionState ExplosionState;

    /// <summary>Next bullet in the list</summary>
    [FieldOffset(0x618)]
    [Source("list link of the manager")]
    public CSBulletIns* Next;

    [FieldOffset(0x620)]
    public ulong Unk_620;

    [FieldOffset(0x628)]
    public ulong Unk_628;
}
