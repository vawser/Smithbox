using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletIns. One live bullet</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x2A2AED0, Size = 0xE30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE30)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Current position</summary>
    [FieldOffset(0x10)]
    [Source("start position from the request, moved by 39A110")]
    public Vector4 Position;

    /// <summary>Current rotation</summary>
    [FieldOffset(0x20)]
    [Source("397850 builds it from the direction")]
    public Quaternion Orientation;

    /// <summary>Current velocity, in metres per second</summary>
    [FieldOffset(0x30)]
    [Source("39A110 adds it to the position")]
    public Vector4 Velocity;

    /// <summary>Velocity in the previous update</summary>
    [FieldOffset(0x40)]
    [Source("39A110 copies +30 here before the step")]
    public Vector4 PreviousVelocity;

    /// <summary>ID that names the bullet in network messages when its emitter has none</summary>
    [FieldOffset(0x54)]
    [Source("39EF10 uses it when +AC0 is -1")]
    public int SyncId;

    /// <summary>Which shot of the emitter this is</summary>
    [FieldOffset(0x58)]
    [Source("taken from the emitter or the network message; 397850 advances the random generator by it")]
    public int ShotNumber;

    /// <summary>Handle of the bullet's attack in the damage manager</summary>
    [FieldOffset(0x5C)]
    [Source("destructor 395B10 gives it to the damage manager's release 528320")]
    public int AttackEntryHandle;

    [FieldOffset(0x60)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    [FieldOffset(0x480)]
    public ulong Unk_480;

    [FieldOffset(0x488)]
    public ulong Unk_488;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    /// <summary>The states the bullet goes through, in order</summary>
    [FieldOffset(0x498)]
    [Source("397C30 indexes it as an int array with +4A0")]
    public nint StateSequence;

    /// <summary>Position in the state sequence</summary>
    [FieldOffset(0x4A0)]
    [Source("index into +498")]
    public int StateIndex;

    /// <summary>Current state: 1 waiting, 2 flying, 3 exploding, 4 ended</summary>
    [FieldOffset(0x4A4)]
    [Source("39A110 and 39BBB0 switch on it")]
    public int State;

    /// <summary>BulletParam ID</summary>
    [FieldOffset(0x4B4)]
    [Source("39E8B0 looks the BulletParam row up with it")]
    public int BulletId;

    /// <summary>Handle of the character that fired it</summary>
    [FieldOffset(0x4C0)]
    [Source("3980D0 resolves it to the shooter")]
    public ulong ShooterHandle;

    /// <summary>EquipParamGoods ID of the item that fired it, or -1</summary>
    [FieldOffset(0x4D4)]
    [Source("39D2C0 looks up EquipParamGoods with it, -1 for none")]
    public int GoodsId;

    /// <summary>Uses the override speed</summary>
    [FieldOffset(0xA70)]
    [Source("39E8B0 takes +A74 instead of Bullet.initVellocity when set")]
    public bool IsSpeedOverridden;

    /// <summary>Launch speed used in place of the param value, in metres per second</summary>
    [FieldOffset(0xA74)]
    [Source("39E8B0 uses it when +A70 is set")]
    public float OverrideSpeed;

    /// <summary>Launch speed set by the shot request, used when 0 or higher</summary>
    [FieldOffset(0xA78)]
    [Source("39E8B0 takes it over the others when it is 0 or more")]
    public float RequestedSpeed;

    /// <summary>Network ID of the emitter that fired it, or -1</summary>
    [FieldOffset(0xAC0)]
    [Source("39EF10 sends it with the shot number, -1 when there is none")]
    public int EmitterSyncId;

    /// <summary>List of what was already hit, shared by the bullets of one shot</summary>
    [FieldOffset(0xAE8)]
    [Source("38FE90 makes it from Bullet.isUseSharedHitList and dmgHitRecordLifeTime, counted by reference")]
    public DmgHitRecord* SharedHitRecord;

    /// <summary>Distance flown so far, in metres</summary>
    [FieldOffset(0xB10)]
    [Source("39E8B0 clears it, compared with Bullet.dist")]
    public float TravelledDistance;

    /// <summary>Life left, in seconds; -1 is endless</summary>
    [FieldOffset(0xB14)]
    [Source("39A110 counts it down from Bullet.life, -1 never ends")]
    public float RemainingLife;

    /// <summary>Life the bullet was given when RemainingLife was last set, in seconds</summary>
    [FieldOffset(0xB18)]
    [Source("39B9A0 stores the same value here and in RemainingLife, 399450 does so for a value from the network; not counted down")]
    public float StartingLife;

    /// <summary>Time until acceleration starts, in seconds</summary>
    [FieldOffset(0xB1C)]
    [Source("393940 sets it from Bullet.accelTime; 39AC30 counts it down and uses no acceleration while it is above 0")]
    public float AccelDelayLeft;

    /// <summary>Time until the next bullet of Bullet.intervalCreateBulletId, in seconds</summary>
    [FieldOffset(0xB20)]
    [Source("reset between Bullet.intervalCreateTimeMin and Max")]
    public float IntervalSpawnTimer;

    /// <summary>Time since the bullet was fired, in seconds</summary>
    [FieldOffset(0xB24)]
    [Source("39A110 adds the frame time")]
    public float Age;

    /// <summary>Child bullets it has fired</summary>
    [FieldOffset(0xB28)]
    [Source("39BBB0 adds one per child bullet")]
    public int SpawnedChildCount;

    /// <summary>vtable of an embedded CS::CSTargetingSystemOwner, whose own fields aren't traced</summary>
    [FieldOffset(0xB30)]
    public nint TargetingSystemOwner;

    [FieldOffset(0xB60)]
    public CSTargetingSystemBase TargetingSystemBase;

    /// <summary>
    /// Bit 0: IsActive. The bullet is live (set when the bullet starts, cleared when it is freed)<br/>
    /// Bit 1: IsStateFinished. The current state is over (set by the state update, moves the sequence on)<br/>
    /// Bit 2: HasEnded. The bullet has hit something or run out of life, so further hits aren't handled (39BB00 sets it on a hit, 39F0C0 when the life is over; 39DCD0 handles hits only while it is off)<br/>
    /// Bit 3: CanHome. Homing is still allowed; on for every bullet from the start, off once it came close enough to its target (constructor sets it, 398280 steers only while it is set and clears it inside Bullet.hormingStopRange)<br/>
    /// Bit 7: HasSpawnedHitBullet. The bullet that follows on a hit or at the end of life has been created (39BB00 and 39F0C0 set it when 39BBB0 has created the chained bullet, so that it isn't created twice)<br/>
    /// </summary>
    [FieldOffset(0xD80)]
    public byte Flags_D80;
    public readonly bool IsActive => (Flags_D80 >> 0 & 1) != 0;
    public readonly bool IsStateFinished => (Flags_D80 >> 1 & 1) != 0;
    public readonly bool HasEnded => (Flags_D80 >> 2 & 1) != 0;
    public readonly bool CanHome => (Flags_D80 >> 3 & 1) != 0;
    public readonly bool HasSpawnedHitBullet => (Flags_D80 >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSfxPassedToChild. Its SFX was handed to the child bullet (set in 39BBB0 when Bullet.isInheritSfxToChild moves the SFX)<br/>
    /// Bit 1: HasReceivedTarget. Its target came from another player's game (set when a target change from the network is applied)<br/>
    /// Bit 2: IsDrawnToFlare. A flare has become its homing target (399C20 sets it when 3A92E0 makes a type 2 field the homing target; 398280 then uses PlayerCommonParam.flareOverrideHomingAngle and flareOverrideHomingStopRange)<br/>
    /// </summary>
    [FieldOffset(0xD81)]
    public byte Flags_D81;
    public readonly bool IsSfxPassedToChild => (Flags_D81 >> 0 & 1) != 0;
    public readonly bool HasReceivedTarget => (Flags_D81 >> 1 & 1) != 0;
    public readonly bool IsDrawnToFlare => (Flags_D81 >> 2 & 1) != 0;

    /// <summary>How the SFX goes away after a hit: Bullet.bulletSfxDeleteType_byHit, or -1</summary>
    [FieldOffset(0xD83)]
    [Source("row +9E, Bullet.bulletSfxDeleteType_byHit; -1 none")]
    public sbyte HitSfxDeleteType;

    [FieldOffset(0xD84)]
    public byte Unk_D84;

    [FieldOffset(0xD90)]
    public CSBulletState BulletState;

    [FieldOffset(0xDC0)]
    public CSBulletState BulletState_DC0;

    [FieldOffset(0xDF0)]
    public CSBulletState BulletState_DF0;

    /// <summary>Next bullet in the list</summary>
    [FieldOffset(0xE18)]
    [Source("list link of the manager")]
    public CSBulletIns* Next;

    [FieldOffset(0xE28)]
    public ulong Unk_E28;
}
