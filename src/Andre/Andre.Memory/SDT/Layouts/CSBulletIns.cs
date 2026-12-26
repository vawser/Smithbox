using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletIns. One live bullet</summary>
[GameClass("NS_SPRJ::SprjBulletIns", Vtable = 0x2A6E8F0, Size = 0xD30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD30)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Current position</summary>
    [FieldOffset(0x10)]
    [Source("B173F0 sets the start position, B13770 moves it")]
    public Vector4 Position;

    /// <summary>Current rotation</summary>
    [FieldOffset(0x20)]
    [Source("B173F0 builds it from the launch direction, B10C10 turns it")]
    public Quaternion Orientation;

    /// <summary>Current velocity, in metres per second</summary>
    [FieldOffset(0x30)]
    [Source("assertion text m_velocity in B14B20; B13770 adds it to the position")]
    public Vector4 Velocity;

    /// <summary>Velocity in the previous update</summary>
    [FieldOffset(0x40)]
    [Source("assertion text m_prevVelocity in B13770")]
    public Vector4 PreviousVelocity;

    /// <summary>ID that names the bullet in network messages when its emitter has none</summary>
    [FieldOffset(0x54)]
    [Source("B17B00 uses it when +B20 is -1")]
    public int SyncId;

    /// <summary>Which shot of the emitter this is</summary>
    [FieldOffset(0x58)]
    [Source("taken from the emitter or the network message; B17B00 sends it with the ID")]
    public int ShotNumber;

    /// <summary>Handle of the bullet's attack in the damage manager</summary>
    [FieldOffset(0x5C)]
    [Source("B0F4F0 clears it; the damage manager's entry is found with it")]
    public int AttackEntryHandle;

    /// <summary>SFX that flies with the bullet</summary>
    [FieldOffset(0x60)]
    [Source("constructor B0F4F0 builds it; B16950 stops it as HitSfxDeleteType says")]
    public FXHGSfxCtrl Sfx;

    /// <summary>The states the bullet goes through, in order</summary>
    [FieldOffset(0x4A0)]
    [Source("B11110 indexes it as an int array with +4A8")]
    public nint StateSequence;

    /// <summary>Position in the state sequence</summary>
    [FieldOffset(0x4A8)]
    [Source("B11110 uses it as the index into +4A0")]
    public int StateIndex;

    /// <summary>Current state: 1 waiting, 2 flying, 3 exploding, 4 ended</summary>
    [FieldOffset(0x4AC)]
    [Source("B13770 stores the current value of the sequence")]
    public int State;

    /// <summary>BehaviorParam row the shot came from</summary>
    [FieldOffset(0x4B0)]
    [Source("B0FC60 hands it to 99FA30, which looks the BehaviorParam row up with it (10B5CF0)")]
    public int BehaviorParamId;

    /// <summary>Bullet param ID</summary>
    [FieldOffset(0x4B4)]
    [Source("B1A960 and B173F0 look the Bullet row up with it")]
    public int BulletId;

    /// <summary>Dummy poly of the shooter the bullet came from</summary>
    [FieldOffset(0x4B8)]
    [Source("B131A0 passes it with the shooter to B0E550, which aims at that dummy poly")]
    public int DummyPolyId;

    /// <summary>Handle of the character that fired it</summary>
    [FieldOffset(0x4BC)]
    [Source("B131A0 and B13770 find the shooter with A4A050")]
    public uint ShooterHandle;

    /// <summary>Magic ID it was cast with, or -1</summary>
    [FieldOffset(0x4C4)]
    [Source("copied from the emitter's launch settings, where B0A660 looks the Magic row up")]
    public int MagicId;

    /// <summary>EquipParamGoods ID of the item that fired it, or -1</summary>
    [FieldOffset(0x4CC)]
    [Source("B164D0 looks up EquipParamGoods with it")]
    public int GoodsId;

    /// <summary>EquipParamWeapon ID the shot counts as fired with</summary>
    [FieldOffset(0x604)]
    [Source("B071D0 copies it from the emitter's launch settings, where B07820 looks EquipParamWeapon up with it")]
    public int WeaponId;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x669)]
    public byte Unk_669;

    /// <summary>Uses the override speed</summary>
    [FieldOffset(0xAB0)]
    [Source("B173F0 takes +AB4 instead of the param's speed when set")]
    public bool IsSpeedOverridden;

    /// <summary>Launch speed used in place of the param value, in metres per second</summary>
    [FieldOffset(0xAB4)]
    [Source("B173F0 uses it when +AB0 is set")]
    public float OverrideSpeed;

    /// <summary>Launch speed set by the shot request, used when 0 or higher</summary>
    [FieldOffset(0xAB8)]
    [Source("B173F0 takes it over the others when it is 0 or more")]
    public float RequestedSpeed;

    /// <summary>Distance, in metres, up to which the bullet flies with its in-range gravity and acceleration</summary>
    [FieldOffset(0xABC)]
    [Source("B07820 makes it from Bullet.dist, the weapon's bowDistRate and the shooter's SpEffects; B14650 compares TravelledDistance with it to change gravity and acceleration")]
    public float EffectiveRange;

    /// <summary>Where the shot starts and which way it points, as three rows of four</summary>
    [FieldOffset(0xAC0)]
    [Source("B071D0 copies it from the emitter's launch settings")]
    public fixed float LaunchTransform[12];

    /// <summary>Place around which bullets with a random start point are created, as three rows of four</summary>
    [FieldOffset(0xAF0)]
    [Source("B071D0 copies it from the emitter's launch settings")]
    public fixed float AreaTransform[12];

    /// <summary>Network ID of the emitter that fired it, or -1</summary>
    [FieldOffset(0xB20)]
    [Source("B17B00 sends it with the shot number, -1 when there is none")]
    public int EmitterSyncId;

    /// <summary>Random number generator of the shot; it is stored here, this is not a pointer</summary>
    [FieldOffset(0xB28)]
    [Source("B173F0 sets it up from the emitter's and advances it by ShotNumber")]
    public nint Random;

    /// <summary>How long SharedHitRecord remembers a hit, in seconds</summary>
    [FieldOffset(0xB40)]
    [Source("B071D0 copies it from the emitter's launch settings, where B09990 fills it from Bullet.dmgHitRecordLifeTime")]
    public float SharedHitRecordLifeTime;

    /// <summary>List of what was already hit, shared by the bullets of one shot</summary>
    [FieldOffset(0xB48)]
    [Source("B1F020 checks and adds the bullet a field touched (995960, 9957F0)")]
    public DmgHitRecord* SharedHitRecord;

    /// <summary>Lock-on point the shot was aimed at, or null</summary>
    [FieldOffset(0xB50)]
    [Source("copied from the shot request like the emitter's +840")]
    public LockOnPoint* AimLockOnPoint;

    /// <summary>The bullet may look for targets on its own</summary>
    [FieldOffset(0xB58)]
    [Source("B12060 searches targets only when it is set and Bullet.autoSearchNPCThinkID is above 0")]
    public bool CanSearchTargets;

    /// <summary>Distance flown so far, in metres</summary>
    [FieldOffset(0xB60)]
    [Source("B173F0 clears it, B14650 compares it with EffectiveRange")]
    public float TravelledDistance;

    /// <summary>Life left, in seconds; -1 is endless</summary>
    [FieldOffset(0xB64)]
    [Source("B13770 counts it down, -1 never ends")]
    public float RemainingLife;

    /// <summary>Life the bullet was given when RemainingLife was last set, in seconds</summary>
    [FieldOffset(0xB68)]
    [Source("B15200 stores the same value here and in RemainingLife, B13020 does so for a value from the network; not counted down")]
    public float StartingLife;

    /// <summary>Time until acceleration starts, in seconds</summary>
    [FieldOffset(0xB6C)]
    [Source("B0DE30 sets it from Bullet.accelTime; B14650 counts it down and uses no acceleration while it is above 0")]
    public float AccelDelayLeft;

    /// <summary>Time until a hit may spawn the next child bullet, in seconds</summary>
    [FieldOffset(0xB70)]
    [Source("inferred: B13770 counts it down; B12D40 spawns the hit bullet through B15E10 only once it ran out; nothing seen raises it above 0")]
    public float ChildSpawnCooldown;

    /// <summary>Time until the next bullet of Bullet.intervalCreateBulletId, in seconds</summary>
    [FieldOffset(0xB78)]
    [Source("B173F0 sets it at random between Bullet.intervalCreateTimeMin and Max")]
    public float IntervalSpawnTimer;

    /// <summary>Time since the bullet was fired, in seconds</summary>
    [FieldOffset(0xB7C)]
    [Source("B13770 adds the frame time")]
    public float Age;

    /// <summary>Child bullets it has fired</summary>
    [FieldOffset(0xB80)]
    [Source("B0F4F0 clears it with Age, child bullets take their number from it")]
    public int SpawnedChildCount;

    /// <summary>Stands for the bullet in its own target search</summary>
    [FieldOffset(0xB88)]
    [Source("constructor B0F4F0 builds it with B21250")]
    public CSBulletTargetingSystemOwner TargetingOwner;

    /// <summary>Finds the bullet's targets when Bullet.autoSearchNPCThinkID is set</summary>
    [FieldOffset(0xBB8)]
    [Source("constructor B0F4F0 builds it with TargetingOwner")]
    public CSTargetingSystemBase TargetingSystem;

    /// <summary>Handle of what the bullet homes in on, or -1</summary>
    [FieldOffset(0xC20)]
    [Source("B0E680 resolves it to a character or object")]
    public uint TargetHandle;

    /// <summary>Lock-on point the bullet homes in on, or null</summary>
    [FieldOffset(0xC28)]
    [Source("B0E680 takes the place from it first while the point is valid; B0E230 counts its users")]
    public LockOnPoint* TargetLockOnPoint;

    /// <summary>Offset from the target, in the target's own directions</summary>
    [FieldOffset(0xC30)]
    [Source("B0E680 turns it with the target and adds it to the target's place")]
    public Vector4 TargetOffset;

    /// <summary>Fixed place the bullet homes in on</summary>
    [FieldOffset(0xC40)]
    [Source("B0E680 falls back to it when there is no target object")]
    public Vector4 TargetPosition;

    /// <summary>What the bullet homes in on: 0 nothing, 1 a lock-on point, 2 a character, 3 an offset or dummy poly of a character, 4 a place in the map</summary>
    [FieldOffset(0xC50)]
    [Source("B0E1E0 sets 0, B0E3B0 1, B0EA30 2, B0E4E0 and B0E550 3, B0EB30 4")]
    public int TargetKind;

    /// <summary>Dummy poly of the target to home in on, or -1</summary>
    [FieldOffset(0xC54)]
    [Source("B0E680 takes that dummy poly of the target when it is 0 or more")]
    public int TargetDummyPolyId;

    /// <summary>The target was set by a target change message this update</summary>
    [FieldOffset(0xC60)]
    [Source("B17B00 clears it and sets it after finding the bullet in the received target changes")]
    public bool HasNetworkTarget;

    /// <summary>Character whose AI is still to be told that the bullet is about to arrive, or -1</summary>
    [FieldOffset(0xC64)]
    [Source("B13770 works out the time until the bullet reaches this character and then warns its AI through 5A5BE0, then stores -1")]
    public uint WarnedTargetHandle;

    /// <summary>
    /// Bit 0: IsActive. The bullet is live (B173F0 sets it; B1EDD0 updates only bullets with it)<br/>
    /// Bit 1: IsStateFinished. The current state is over (B13770 stores the result of the state's update and then moves the sequence on)<br/>
    /// Bit 2: HasEnded. The bullet is to end in this update (B154C0 sets it on a hit, B1A960 when its emitter's limit is reached; B13770 then ends the bullet (B17C30))<br/>
    /// Bit 3: CanHome. Homing is still allowed; off once it came within Bullet.hormingStopRange of its target (constructor sets it; B11270 steers only while it is set and clears it near the target)<br/>
    /// Bit 4: IsSfxReleasePending. The flying SFX is to be let go of at the next update (B10940 sets it when the bullet ends; B13770 clears it)<br/>
    /// Bit 5: HasMoved. The first update after the launch is over (B173F0 clears it, B13770 sets it in the first update and takes another path once it is set)<br/>
    /// Bit 7: HasSpawnedHitBullet. The bullet that follows on a hit or at the end of life has been created (B154C0 sets it and only creates the bullet when it is off)<br/>
    /// </summary>
    [FieldOffset(0xC6C)]
    public byte Flags_C6C;
    public readonly bool IsActive => (Flags_C6C >> 0 & 1) != 0;
    public readonly bool IsStateFinished => (Flags_C6C >> 1 & 1) != 0;
    public readonly bool HasEnded => (Flags_C6C >> 2 & 1) != 0;
    public readonly bool CanHome => (Flags_C6C >> 3 & 1) != 0;
    public readonly bool IsSfxReleasePending => (Flags_C6C >> 4 & 1) != 0;
    public readonly bool HasMoved => (Flags_C6C >> 5 & 1) != 0;
    public readonly bool HasSpawnedHitBullet => (Flags_C6C >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: IsSfxPassedToChild. Its SFX was handed to the child bullet (B15570 sets it when the child takes the SFX over)<br/>
    /// Bit 1: HasReachedTarget. The bullet came within Bullet.disappearDistanceToTarget of the target, so its flight ends (B13770 stores the result of B15360 each update, which compares the distance with Bullet.disappearDistanceToTarget; the bullet moves on to its end when it is on)<br/>
    /// </summary>
    [FieldOffset(0xC6D)]
    public byte Flags_C6D;
    public readonly bool IsSfxPassedToChild => (Flags_C6D >> 0 & 1) != 0;
    public readonly bool HasReachedTarget => (Flags_C6D >> 1 & 1) != 0;

    /// <summary>How the SFX goes away after a hit: Bullet.bulletSfxDeleteType_byHit, or -1</summary>
    [FieldOffset(0xC70)]
    [Source("B16FA0 copies Bullet.bulletSfxDeleteType_byHit; B16950 stops the SFX by it")]
    public int HitSfxDeleteType;

    /// <summary>How the SFX goes away at the end of life: Bullet.bulletSfxDeleteType_byLifeDead, or -1</summary>
    [FieldOffset(0xC74)]
    [Source("B10940 copies Bullet.bulletSfxDeleteType_byLifeDead; B16950 uses it when +C70 is -1")]
    public int EndSfxDeleteType;

    /// <summary>Handles state 1, waiting</summary>
    [FieldOffset(0xC78)]
    [Source("constructor B0F4F0 builds it with B205D0; B11110 uses it for state 1")]
    public CSBulletWaitState WaitState;

    /// <summary>Handles state 2, flying</summary>
    [FieldOffset(0xCB0)]
    [Source("constructor B0F4F0 builds it; B11110 uses it for state 2")]
    public CSBulletFlyState FlyState;

    /// <summary>Handles state 3, exploding</summary>
    [FieldOffset(0xCE8)]
    [Source("vtable of an embedded NS_SPRJ::SprjBulletExplosionState, whose own fields aren't traced")]
    public nint ExplosionState;

    /// <summary>Not named yet. Seen: address passed as rcx to 10B7AD0; passed as rdx to 10B7960.</summary>
    [FieldOffset(0xCF0)]
    public uint Unk_CF0;

    /// <summary>Next bullet in the list</summary>
    [FieldOffset(0xD18)]
    [Source("B1EDD0 follows it")]
    public CSBulletIns* Next;

    /// <summary>Debug: drawing item in the bullet's menu</summary>
    [FieldOffset(0xD20)]
    [Source("B10780 stores the drawing item of the menu here, B106D0 frees it")]
    public nint DebugMenuDrawItem;

    /// <summary>Debug: menu of the bullet</summary>
    [FieldOffset(0xD28)]
    [Source("B10780 makes the menu \"SprjBulletIns::DebugMenu\", B106D0 frees it")]
    public nint DebugMenu;
}
