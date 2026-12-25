using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletIns. One live bullet</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x2A2AED0, Size = 0xE30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE30)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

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

    /// <summary>SFX that flies with the bullet</summary>
    [FieldOffset(0x60)]
    [Source("constructor 395820 builds it; 39D8A0 stops it as HitSfxDeleteType says")]
    public FXHGSfxCtrl Sfx;

    /// <summary>Object the bullet's sounds play on</summary>
    [FieldOffset(0x480)]
    [Source("39E100 plays the bullet's sounds on it, 39D820 stops and frees it")]
    public MoWwiseSoundObj* Sound;

    /// <summary>Running sound of the bullet; an invalid ID when there is none</summary>
    [FieldOffset(0x488)]
    [Source("39E100 stores what the first Play event returns, 39F740 stops the sound with it")]
    public ulong SoundPlayId1;

    /// <summary>Second running sound of the bullet; an invalid ID when there is none</summary>
    [FieldOffset(0x490)]
    [Source("39E100 stores what the second Play event returns, 39F740 stops the sound with it")]
    public ulong SoundPlayId2;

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

    /// <summary>Its hits are sent to the other players</summary>
    [FieldOffset(0x64B)]
    [Source("39DCD0 adds a bullet hit message for the other players (3A4B90) when it is set")]
    public bool IsHitSynced;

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

    /// <summary>Random number generator of the shot</summary>
    [FieldOffset(0xAC8)]
    [Source("39E8B0 sets it up from the emitter's and advances it by ShotNumber")]
    public nint Random;

    /// <summary>List of what was already hit, shared by the bullets of one shot</summary>
    [FieldOffset(0xAE8)]
    [Source("38FE90 makes it from Bullet.isUseSharedHitList and dmgHitRecordLifeTime, counted by reference")]
    public DmgHitRecord* SharedHitRecord;

    /// <summary>The bullet may look for targets on its own</summary>
    [FieldOffset(0xB0C)]
    [Source("398810 searches targets only when it is set and Bullet.autoSearchNPCThinkID is above 0")]
    public bool CanSearchTargets;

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

    /// <summary>Stands for the bullet in its own target search</summary>
    [FieldOffset(0xB30)]
    [Source("constructor 395820 builds it with 3AC250")]
    public CSBulletTargetingSystemOwner TargetingOwner;

    /// <summary>Finds the bullet's targets when Bullet.autoSearchNPCThinkID is set</summary>
    [FieldOffset(0xB60)]
    [Source("constructor 395820 builds it with TargetingOwner")]
    public CSTargetingSystemBase TargetingSystem;

    /// <summary>What the bullet homes in on: 0 nothing, 1 to 3 a point on a character, 4 a point on the map, 5 a height above a character's feet</summary>
    [FieldOffset(0xD30)]
    [Source("394920 works out the target's place by it")]
    public byte TargetKind;

    /// <summary>Character that is homed in on</summary>
    [FieldOffset(0xD38)]
    [Source("394820 sends it for every kind but 4, constructor 393D40 sets -1")]
    public ulong TargetHandle;

    /// <summary>Lock-on point that is homed in on</summary>
    [FieldOffset(0xD40)]
    [Source("393DB0 counts its users up and down in the point")]
    public nint TargetLockPoint;

    /// <summary>Place on the map that is homed in on, for kind 4</summary>
    [FieldOffset(0xD64)]
    [Source("395310 stores a place and its map ID when it sets kind 4")]
    public Vector3 MapTargetPosition;

    /// <summary>Map MapTargetPosition is relative to</summary>
    [FieldOffset(0xD70)]
    [Source("395310 stores a place and its map ID when it sets kind 4")]
    public int MapTargetMapId;

    /// <summary>
    /// Bit 0: IsActive. The bullet is live (set when the bullet starts, cleared when it is freed)<br/>
    /// Bit 1: IsStateFinished. The current state is over (set by the state update, moves the sequence on)<br/>
    /// Bit 2: HasEnded. The bullet has hit something or run out of life, so further hits aren't handled (39BB00 sets it on a hit, 39F0C0 when the life is over; 39DCD0 handles hits only while it is off)<br/>
    /// Bit 3: CanHome. Homing is still allowed; on for every bullet from the start, off once it came close enough to its target (constructor sets it, 398280 steers only while it is set and clears it inside Bullet.hormingStopRange)<br/>
    /// Bit 4: IsSfxReleasePending. The flying SFX is to be let go of at the next update (39A110 lets go of Sfx when it is set, then clears it)<br/>
    /// Bit 5: HasMoved. The first update after the launch is over (39E8B0 clears it, 39A110 sets it in the first update and takes another path once it is set)<br/>
    /// Bit 7: HasSpawnedHitBullet. The bullet that follows on a hit or at the end of life has been created (39BB00 and 39F0C0 set it when 39BBB0 has created the chained bullet, so that it isn't created twice)<br/>
    /// </summary>
    [FieldOffset(0xD80)]
    public byte Flags_D80;
    public readonly bool IsActive => (Flags_D80 >> 0 & 1) != 0;
    public readonly bool IsStateFinished => (Flags_D80 >> 1 & 1) != 0;
    public readonly bool HasEnded => (Flags_D80 >> 2 & 1) != 0;
    public readonly bool CanHome => (Flags_D80 >> 3 & 1) != 0;
    public readonly bool IsSfxReleasePending => (Flags_D80 >> 4 & 1) != 0;
    public readonly bool HasMoved => (Flags_D80 >> 5 & 1) != 0;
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

    /// <summary>How the SFX goes away when it was not a hit that ended the bullet, or -1 for what the row says</summary>
    [FieldOffset(0xD84)]
    [Source("39D8A0 uses it when HitSfxDeleteType is -1, and the Bullet row when both are")]
    public sbyte EndSfxDeleteType;

    /// <summary>Handles state 1, waiting</summary>
    [FieldOffset(0xD90)]
    [Source("constructor 395820 builds it with 3AB910; 398880 uses it for state 1")]
    public CSBulletWaitState WaitState;

    /// <summary>Handles state 2, flying</summary>
    [FieldOffset(0xDC0)]
    [Source("constructor 395820 builds it with 3938C0; 398880 uses it for state 2")]
    public CSBulletFlyState FlyState;

    /// <summary>Handles state 3, exploding</summary>
    [FieldOffset(0xDF0)]
    [Source("vtable of an embedded CS::CSBulletExplosionState, whose own fields aren't traced")]
    public nint ExplosionState;

    /// <summary>Not named yet. Seen: passed as rdx to D36CC0 reads Bullet.atkId_Bullet, Bullet.sfxId_Bullet.</summary>
    [FieldOffset(0xE00)]
    public uint Unk_E00;

    /// <summary>Next bullet in the list</summary>
    [FieldOffset(0xE18)]
    [Source("list link of the manager")]
    public CSBulletIns* Next;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0xE20)]
    public ulong Unk_E20;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to virtual 38 of CS::CSBulletIns; set to 0.</summary>
    [FieldOffset(0xE28)]
    public ulong Unk_E28;
}
