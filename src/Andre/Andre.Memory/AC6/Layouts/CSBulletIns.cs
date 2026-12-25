using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBulletIns. One live bullet, missile, laser or funnel</summary>
[GameClass("CS::CSBulletIns", Vtable = 0x37C2DE8, Size = 0x1920)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1920)]
public unsafe struct CSBulletIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>Where the bullet was fired from</summary>
    [FieldOffset(0x10)]
    [Source("69D4A0 writes the request's position here and to +30; nothing moves it afterwards")]
    public Vector4 StartPosition;

    /// <summary>Position in the previous update</summary>
    [FieldOffset(0x20)]
    [Source("690D80 copies +30 here before the step; 69A170 checks the path between the two")]
    public Vector4 PreviousPosition;

    /// <summary>Current position</summary>
    [FieldOffset(0x30)]
    [Source("69D4A0 sets it from the request; 68E400 and 69B6B0 move it")]
    public Vector4 Position;

    /// <summary>Current rotation</summary>
    [FieldOffset(0x40)]
    [Source("69D4A0 builds it from the launch direction, 6887C0 gives it to the SFX")]
    public Quaternion Orientation;

    /// <summary>Velocity the bullet's own launch gave it, in metres per second</summary>
    [FieldOffset(0x60)]
    [Source("69D4A0: launch direction times Bullet.initVellocity or the override speed")]
    public Vector4 LaunchVelocity;

    /// <summary>Velocity taken over from the shooter, in metres per second</summary>
    [FieldOffset(0x70)]
    [Source("69D4A0 takes it from the request and adds it to LaunchVelocity")]
    public Vector4 InheritedVelocity;

    /// <summary>Current velocity, in metres per second</summary>
    [FieldOffset(0x80)]
    [Source("69A170 turns it on a reflection, 69ECB0 on a ricochet, 68E400 moves the bullet by it")]
    public Vector4 Velocity;

    /// <summary>Velocity the bullet settles into after a ricochet</summary>
    [FieldOffset(0x90)]
    [Source("69ECB0 works it out with TentativePlayerParam.originalVecRateAtLast; 6935D0 blends Velocity into it over TentativePlayerParam.changeVelocityTimeFromRicochetting")]
    public Vector4 RicochetVelocity;

    /// <summary>Velocity in the previous update</summary>
    [FieldOffset(0xA0)]
    [Source("690D80 copies Velocity here before the step; 68E400 mixes it in by Bullet.prevVelocityDirRate")]
    public Vector4 PreviousVelocity;

    /// <summary>Point the bullet flies or shoots towards</summary>
    [FieldOffset(0xD0)]
    [Source("6A0AE0 and the funnel state 681580 store the aimed point here")]
    public Vector4 TargetPosition;

    /// <summary>Character the bullet ricocheted off</summary>
    [FieldOffset(0xF0)]
    [Source("68DFD0 stores the character it bounces off, 696210 then makes no hit bullet; 69ECB0 allows no second ricochet while it is set")]
    public nint RicochetTarget;

    /// <summary>Point that lets others lock on to the bullet</summary>
    [FieldOffset(0xF8)]
    [Source("69D4A0 makes one when Bullet byte D1 bit 6 is set and gives it a range bonus of 5")]
    public LockOnPoint* LockOnPoint;

    /// <summary>The states the bullet goes through, in order</summary>
    [FieldOffset(0x110)]
    [Source("690D80 indexes it as an int array with StateIndex")]
    public nint StateSequence;

    /// <summary>Feeds the speed of the bullet to its SFX</summary>
    [FieldOffset(0x118)]
    [Source("6A16A0 gives it the speed of the bullet, 698AD0 lets go of it")]
    public nint SfxController;

    /// <summary>Not named yet. Seen: passed as rcx to 13FD940; tested for 0; set to 0.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Next bullet in the list</summary>
    [FieldOffset(0x128)]
    [Source("list link of the manager, 6AB7F0 and 6AA740")]
    public CSBulletIns* Next;

    /// <summary>Place the bullet's sounds are heard from</summary>
    [FieldOffset(0x130)]
    [Source("69BEC0 creates it, 6992F0 moves it with the bullet")]
    public CSFD4LocationMtx44Entity* SoundLocation;

    /// <summary>Object the bullet's sounds play on</summary>
    [FieldOffset(0x138)]
    [Source("69BEC0 creates it and plays the fly sound on it")]
    public MoWwiseSoundObj* FlySound;

    /// <summary>Asset that flies with the bullet</summary>
    [FieldOffset(0x158)]
    [Source("69D4A0 for Bullet.bGenerateAssetFollow; 6964E0 hands it on for isInheritFollowAssetToChild; 68A9E0 compares it with the empty handle")]
    public ulong FollowAssetHandle;

    /// <summary>Not named yet. Seen: points to an object: reads its +20 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>ID of the emitter that fired it</summary>
    [FieldOffset(0x170)]
    [Source("6AA490 finds the emitter by its low 14 bits, or by the whole number for those outside the pool (emitter +418)")]
    public int EmitterId;

    /// <summary>Network ID of the emitter that fired it</summary>
    [FieldOffset(0x174)]
    [Source("67B680 passes the emitter's +41C; 69D240 and 6A84C0 write it into the network messages")]
    public int EmitterSyncId;

    /// <summary>Which shot of the emitter this is</summary>
    [FieldOffset(0x178)]
    [Source("69D4A0 keeps it from the launch; 69EAA0 and 68FBA0 name the shot by it")]
    public int ShotNumber;

    /// <summary>Main attack of the bullet in the damage manager</summary>
    [FieldOffset(0x180)]
    [Source("6949A0 moves this attack with the bullet, 6A2440 gives it back to the damage manager")]
    public int AttackHandle;

    /// <summary>Second attack of the bullet, used for hits on the map</summary>
    [FieldOffset(0x184)]
    [Source("6949A0 moves it, 69A170 uses it for the hits on the map")]
    public int MapHitAttackHandle;

    /// <summary>Third attack of the bullet in the damage manager</summary>
    [FieldOffset(0x188)]
    [Source("6949A0 moves it with the bullet, 6A2440 gives it back")]
    public int AttackHandle3;

    /// <summary>Fourth attack of the bullet in the damage manager</summary>
    [FieldOffset(0x18C)]
    [Source("6949A0 moves it with the bullet, 6A2440 gives it back")]
    public int AttackHandle4;

    /// <summary>Position in the state sequence</summary>
    [FieldOffset(0x194)]
    [Source("690D80 reads StateSequence with it, moved on by 69F540")]
    public int StateIndex;

    /// <summary>Distance flown so far, in metres</summary>
    [FieldOffset(0x198)]
    [Source("69D4A0 clears it, 68EBF0 and 6949A0 compare it with the perf and out-of-range distances of the Bullet row")]
    public float TravelledDistance;

    /// <summary>Angle the bullet has turned by so far, in degrees</summary>
    [FieldOffset(0x19C)]
    [Source("6935D0 adds the angle between Velocity and PreviousVelocity, times 57.29578")]
    public float TurnedAngle;

    /// <summary>Time since the bullet was fired, in seconds</summary>
    [FieldOffset(0x1A0)]
    [Source("690D80 adds the frame time, 681580 and 6935D0 compare it")]
    public float Age;

    /// <summary>Life left, in seconds; -1 or lower is endless</summary>
    [FieldOffset(0x1A4)]
    [Source("6A09E0 sets it from Bullet.life and lifeAddRand; 69ECB0 replaces it with the ricochet life; 690D80 counts it down; 68D660 ends the bullet between 0 and -1")]
    public float RemainingLife;

    /// <summary>Distance after which the bullet ends, in metres; below 0 for no limit</summary>
    [FieldOffset(0x1A8)]
    [Source("6A09E0 sets it from Bullet.lifeMoveDist and lifeMoveDistAddRand; 68D660 ends the bullet when TravelledDistance reaches it")]
    public float MaxMoveDistance;

    /// <summary>Time until the acceleration starts, in seconds</summary>
    [FieldOffset(0x1AC)]
    [Source("6935D0 counts it down and calls 69A080 when it reaches 0")]
    public float AccelDelayLeft;

    /// <summary>Time until the bullet can hit again, in seconds. Nothing found sets it above 0.</summary>
    [FieldOffset(0x1B0)]
    [Source("685A20 and 68DFD0 let no hit through while it is above 0; 690D80 counts it down; every write found sets it to 0")]
    public float HitCooldownLeft;

    /// <summary>Time until the next bullet of Bullet.intervalCreateBulletId, in seconds</summary>
    [FieldOffset(0x1B4)]
    [Source("69D4A0 draws it between Bullet.intervalCreateTimeMin and Max")]
    public float IntervalSpawnTimer;

    /// <summary>Time the bullet has been in the state that fires child bullets, in seconds</summary>
    [FieldOffset(0x1B8)]
    [Source("693400 adds the frame time and waits until it reaches Bullet.intervalCreateWaitTime before the first child")]
    public float IntervalSpawnAge;

    /// <summary>Random factor on the bullet's performance</summary>
    [FieldOffset(0x1BC)]
    [Source("69D4A0: 1 minus a random share of Bullet.perfRandomRate; 6935D0 and 699AE0 multiply the acceleration, the highest speed, the brakes and the homing time by it")]
    public float RandomPerformanceRate;

    /// <summary>Seconds since the ricochet, while Velocity changes into RicochetVelocity</summary>
    [FieldOffset(0x1C0)]
    [Source("69ECB0 clears it, 6935D0 counts it up to TentativePlayerParam.changeVelocityTimeFromRicochetting")]
    public float RicochetBlendTime;

    /// <summary>Not named yet. Seen: subss a calculation with CSBulletIns&lt;CS::CSBulletIns&gt;+1C8; set to 0.</summary>
    [FieldOffset(0x1C4)]
    public float Unk_1C4;

    /// <summary>Not named yet. Seen: used in addss with CSBulletIns&lt;CS::CSBulletIns&gt;+1C8; addss CSBulletIns&lt;CS::CSBulletIns&gt;+1C8.</summary>
    [FieldOffset(0x1C8)]
    public float Unk_1C8;

    /// <summary>Life left after the parent bullet ended, in seconds; -1 when not used</summary>
    [FieldOffset(0x1E0)]
    [Source("690D80 sets it to Age times Bullet.parentDeadLifeTimeRate once the bullet at ParentBulletHandle is gone, -1 before")]
    public float ParentDeadLifeLeft;

    /// <summary>Child bullets it has fired</summary>
    [FieldOffset(0x1FC)]
    [Source("693400 stops at Bullet.intervalCreateBulletMax; 6964E0 seeds each child with it and adds one")]
    public int SpawnedChildCount;

    /// <summary>Hits the bullet itself can take before it breaks</summary>
    [FieldOffset(0x200)]
    [Source("69D4A0 copies Bullet.breakableDurable")]
    public int RemainingDurability;

    /// <summary>Extra time added to each update to catch up with the network delay, in seconds</summary>
    [FieldOffset(0x204)]
    [Source("690D80 works it out from LatencyLeft for Bullet.isProgressNetworkLatency, between 0.005 and LatencyLeft")]
    public float LatencyStepTime;

    /// <summary>Network delay the bullet has yet to catch up, in seconds</summary>
    [FieldOffset(0x208)]
    [Source("690D80 sets it to half of what the shooter's manipulator virtual 228 returns")]
    public float LatencyLeft;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x210)]
    public nint FD4Time;

    /// <summary>Current state: 1 waiting, 2 flying, 3 funnel, 4 exploding, 5 ended</summary>
    [FieldOffset(0x228)]
    [Source("690D80 copies StateSequence at StateIndex here and starts the state object that belongs to it; 69D1E0 takes that state's row")]
    public int State;

    /// <summary>
    /// Bit 0: IsActive. The bullet is live (69D4A0 sets it; 6A34C0, 6A3F90 and 6A87B0 update only bullets with it)<br/>
    /// Bit 1: IsStateFinished. The current state is over (690D80 clears it for each new state and stores the state's result in it)<br/>
    /// Bit 2: HasEnded. The bullet is to end at the next update (6A9BA0 and 681580 set it; 690D80 then jumps to state 5 (69F540) and clears it)<br/>
    /// Bit 3: CanHome. Homing is still allowed (constructor 685E60 sets it, 699AE0 tests it before homing, 68BFE0 clears it)<br/>
    /// Bit 4: IsSfxReleasePending. The flying SFX is to be let go of at the next update (68AA00 sets it with EndSfxDeleteType; 690D80 lets go of the SFX (698AD0) and clears it)<br/>
    /// Bit 5: IsAssetReleasePending. The asset that flies with the bullet is to be let go of at the next update (68A9E0 sets it when FollowAssetHandle is valid; 690D80 then calls 6989B0)<br/>
    /// Bit 6: HasMoved. The first update after the launch is over (69D4A0 clears it, 690D80 sets it in the first update)<br/>
    /// Bit 7: HasHitWater. The bullet has touched water (68E400, together with Bullet.isIgnoreMoveStateIfHitWater)<br/>
    /// </summary>
    [FieldOffset(0x22C)]
    public byte Flags_22C;
    public readonly bool IsActive => (Flags_22C >> 0 & 1) != 0;
    public readonly bool IsStateFinished => (Flags_22C >> 1 & 1) != 0;
    public readonly bool HasEnded => (Flags_22C >> 2 & 1) != 0;
    public readonly bool CanHome => (Flags_22C >> 3 & 1) != 0;
    public readonly bool IsSfxReleasePending => (Flags_22C >> 4 & 1) != 0;
    public readonly bool IsAssetReleasePending => (Flags_22C >> 5 & 1) != 0;
    public readonly bool HasMoved => (Flags_22C >> 6 & 1) != 0;
    public readonly bool HasHitWater => (Flags_22C >> 7 & 1) != 0;

    /// <summary>
    /// Bit 0: HasSpawnedHitBullet. The bullet that follows a hit was created (696210 creates the hit bullet only while it is off)<br/>
    /// Bit 1: IsSfxPassedToChild. Its SFX was handed to the child bullet (6964E0 sets it when Bullet.isInheritSfxToChild moves the SFX; 698AD0 then leaves the SFX alone)<br/>
    /// Bit 5: HasStoppedReflecting. The bullet came to rest and no longer bounces (69A170 sets it when the bullet is slower than Bullet.reflectLimitSpeed and the surface flatter than reflectLimitAngle; 6935D0 then no longer changes the speed)<br/>
    /// </summary>
    [FieldOffset(0x22D)]
    public byte Flags_22D;
    public readonly bool HasSpawnedHitBullet => (Flags_22D >> 0 & 1) != 0;
    public readonly bool IsSfxPassedToChild => (Flags_22D >> 1 & 1) != 0;
    public readonly bool HasStoppedReflecting => (Flags_22D >> 5 & 1) != 0;

    /// <summary>Bit 2: HasReachedGoal. The bullet has reached its goal and ends (690D80 sets it when the path of the update comes within Bullet.goalCondDist of the aimed point; 68D660 then ends the bullet)</summary>
    [FieldOffset(0x22E)]
    public byte Flags_22E;
    public readonly bool HasReachedGoal => (Flags_22E >> 2 & 1) != 0;

    /// <summary>
    /// Bit 0: IsParentDeadLifeOver. The time after the parent bullet's end is over (690D80 sets it when ParentDeadLifeLeft falls below 0; 68D660 then ends the bullet)<br/>
    /// Bit 1: EndsWithShooter. The bullet ends when its shooter is destroyed (68D660 ends the bullet when it is set and the shooter is gone or dead)<br/>
    /// Bit 5: IsLatencyPending. The network delay is still to be worked out (69D4A0 sets it when its caller asks for it; 690D80 works out LatencyLeft while it is set and clears it)<br/>
    /// </summary>
    [FieldOffset(0x22F)]
    public byte Flags_22F;
    public readonly bool IsParentDeadLifeOver => (Flags_22F >> 0 & 1) != 0;
    public readonly bool EndsWithShooter => (Flags_22F >> 1 & 1) != 0;
    public readonly bool IsLatencyPending => (Flags_22F >> 5 & 1) != 0;

    /// <summary>How the SFX goes away after a hit, or -1</summary>
    [FieldOffset(0x230)]
    [Source("69A170 takes Bullet.bulletSfxDeleteType_byHit; 698AD0 uses it first, -1 none")]
    public sbyte HitSfxDeleteType;

    /// <summary>How the SFX goes away when it was not a hit that ended the bullet, or -1 for what the row says</summary>
    [FieldOffset(0x231)]
    [Source("698AD0 uses it when HitSfxDeleteType is -1, then Bullet.bulletSfxDeleteType_byLifeDead")]
    public sbyte EndSfxDeleteType;

    /// <summary>Running fly sound of the bullet</summary>
    [FieldOffset(0x234)]
    [Source("69BEC0 keeps what 165E110 returned for the fly sound")]
    public int FlySoundPlayId;

    /// <summary>Not named yet. Seen: returned by 8E0030; set to argument xmm1.</summary>
    [FieldOffset(0x240)]
    public float Unk_240;

    /// <summary>Where the shooter's weapon was when it fired</summary>
    [FieldOffset(0x2A4)]
    [Source("69D4A0 takes it from the shooter (73CB10) for the weapon slot, 6964E0 hands it on")]
    public Vector3 ShooterPosition;

    /// <summary>Handles state 1, waiting</summary>
    [FieldOffset(0x2B0)]
    [Source("constructor 685E60 builds it with 6B5060; 690D80 uses it for state 1")]
    public CSBulletState WaitState;

    /// <summary>Handles state 2, flying (class CSBulletFlyState)</summary>
    [FieldOffset(0x2E8)]
    [Source("constructor 6809E0; 690D80 uses it for state 2, vtable functions 680A60 and 680B00")]
    public nint FlyState;

    /// <summary>Handles state 4, exploding</summary>
    [FieldOffset(0x320)]
    [Source("constructor 6805D0; 690D80 uses it for state 4")]
    public nint ExplosionState;

    /// <summary>Not named yet. Seen: passed as r8 to 696210.</summary>
    [FieldOffset(0x32C)]
    public uint Unk_32C;

    /// <summary>Handles state 3, a funnel that flies out, shoots and returns</summary>
    [FieldOffset(0x350)]
    [Source("constructor 680DE0; 690D80 uses it for state 3, its update 681580 reads the funnel members of TentativePlayerParam")]
    public nint FunnelState;

    /// <summary>What the funnel does: 0 flies to its place around the target, 1 brakes and holds its place, 3 flies back to the shooter</summary>
    [FieldOffset(0x380)]
    [Source("FunnelState+30; 6811F0 clears it; 681580 aims at the place around the target at 0 and 1, brakes there at 1, and aims at the shooter at 3")]
    public byte FunnelPhase;

    /// <summary>Place the funnel takes, relative to its target</summary>
    [FieldOffset(0x390)]
    [Source("681580 adds it to the target's place to get TargetPosition")]
    public Vector4 FunnelOffset;

    /// <summary>Point the funnel's place is measured from</summary>
    [FieldOffset(0x3A0)]
    [Source("6811F0 copies TargetPosition here; 681580 adds FunnelOffset to it")]
    public Vector4 FunnelCenter;

    /// <summary>The funnel has reached its place and shoots</summary>
    [FieldOffset(0x3B8)]
    [Source("681580 sets it within TentativePlayerParam.funnelShootLength of the place or after funnelShootStartTime, and only then fires child bullets (693400)")]
    public bool IsFunnelShooting;

    /// <summary>SFX that flies with the bullet</summary>
    [FieldOffset(0x400)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint Sfx;

    /// <summary>Second SFX that flies with the bullet</summary>
    [FieldOffset(0x6F0)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint AdditionalSfx;

    /// <summary>inferred: Thruster SFX of a missile</summary>
    [FieldOffset(0x9E0)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint ThrusterSfx;

    /// <summary>Not named yet. Seen: address passed as rdx to 68BB00; address passed as rdx to 674F30; address passed as rdx to 674390.</summary>
    [FieldOffset(0xCD0)]
    public uint Unk_CD0;

    /// <summary>BulletParam ID the bullet was fired with</summary>
    [FieldOffset(0xCD4)]
    [Source("69D4A0 looks the Bullet row up with it")]
    public int BulletId;

    /// <summary>Handle of the character that fired it</summary>
    [FieldOffset(0xCE0)]
    [Source("690D80 resolves it to the shooter with 97F220")]
    public ulong ShooterHandle;

    /// <summary>EquipParamGoods ID of the item that fired it, or -1</summary>
    [FieldOffset(0xCF4)]
    [Source("698380 looks up EquipParamGoods with it")]
    public int GoodsId;

    /// <summary>AtkParam ID of the bullet's hits</summary>
    [FieldOffset(0xD00)]
    [Source("158D740 gets it with AttackTable to find the row")]
    public int AttackId;

    /// <summary>Table AttackId is looked up in: 0 or 1, the NPC or the player table of AtkParam</summary>
    [FieldOffset(0xD04)]
    [Source("158D740 takes the table by it")]
    public int AttackTable;

    /// <summary>Not named yet. Seen: address passed as rdx to 682A00; address passed as rdx to 682830.</summary>
    [FieldOffset(0xED0)]
    public byte Unk_ED0;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object.</summary>
    [FieldOffset(0xFB8)]
    public byte Unk_FB8;

    /// <summary>Uses the override speed</summary>
    [FieldOffset(0xFBC)]
    [Source("69D4A0 takes OverrideSpeed instead of Bullet.initVellocity when set")]
    public bool IsSpeedOverridden;

    /// <summary>Launch speed used in place of the param value, in metres per second</summary>
    [FieldOffset(0x12B0)]
    [Source("69D4A0 uses it when IsSpeedOverridden is set")]
    public float OverrideSpeed;

    /// <summary>Launch speed set by the shot request, used when 0 or higher</summary>
    [FieldOffset(0x12B4)]
    [Source("69D4A0 takes it over the others when it is 0 or more")]
    public float RequestedSpeed;

    /// <summary>Distance up to which the bullet keeps its full performance, in metres</summary>
    [FieldOffset(0x12B8)]
    [Source("6935D0 changes from Bullet.gravityInRange and accelInRange to the outRange values when TravelledDistance passes it; 6949A0 then lowers the attack by TentativePlayerParam.bullet_OverRangeDecayRate_P or _E")]
    public float EffectiveDistance;

    /// <summary>Place and direction given with the shot request, three rows of four numbers with the position in the last of each</summary>
    [FieldOffset(0x12C0)]
    [Source("part of the shot request that the bullet keeps (request +5F0), from which the emitter takes the start matrix; 6935D0 speeds the bullet up along its forward direction")]
    public fixed float LaunchMatrix[12];

    /// <summary>Weapon slot of the shooter that fired it</summary>
    [FieldOffset(0x12F8)]
    [Source("69D4A0 passes it to 73CB10 for ShooterPosition and to 903C20 for the weapon")]
    public byte ShooterWeaponSlot;

    /// <summary>ID that the emitter has in the game of the player who fired the bullet; -1 for a bullet of this game</summary>
    [FieldOffset(0x1314)]
    [Source("674B20 stores it for a bullet launched by a network message, -1 otherwise; 69EAA0 uses it in place of EmitterId, 6908E0 and 6AA900 match messages by it, 68FBA0 sends messages only when it is -1")]
    public int SenderEmitterId;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object.</summary>
    [FieldOffset(0x1340)]
    public byte Unk_1340;

    /// <summary>Not named yet. Seen: passed as xmm1 to 6B0450; copied to another object.</summary>
    [FieldOffset(0x1344)]
    public float Unk_1344;

    /// <summary>Not named yet. Seen: copied to CSBulletIns&lt;CS::CSBulletIns&gt;+2AC ShooterPosition+8; copied to another object.</summary>
    [FieldOffset(0x1350)]
    public uint Unk_1350;

    /// <summary>Target for which the results of the hit are given beforehand; -1 for none</summary>
    [FieldOffset(0x1358)]
    [Source("68EBF0 takes the four bytes at 1360 as the results of a hit when the target has this handle; 674390 copies it to child bullets, nothing found sets it")]
    public ulong HitOverrideHandle;

    /// <summary>Handle of the bullet that made this one</summary>
    [FieldOffset(0x1368)]
    [Source("690D80 looks the bullet up with 6AA740 for Bullet.isParentDeadLife")]
    public ulong ParentBulletHandle;

    /// <summary>Not named yet. Seen: copied to CSBulletIns&lt;CS::CSBulletIns&gt;+158 FollowAssetHandle; copied to another object.</summary>
    [FieldOffset(0x1370)]
    public ulong Unk_1370;

    /// <summary>Not named yet. Seen: compared with 0; copied to another object.</summary>
    [FieldOffset(0x1378)]
    public byte Unk_1378;

    /// <summary>Not named yet. Seen: copied to CSBulletIns&lt;CS::CSBulletIns&gt;+40 Orientation; set to a calculation with a calculation with a calculation with a calculation with the result of 37F970; copied to another object.</summary>
    [FieldOffset(0x1380)]
    public Vector4 Unk_1380;

    /// <summary>Finds the bullet's targets by itself</summary>
    [FieldOffset(0x1428)]
    [Source("constructor 685E60 builds it with 5FA950")]
    public CSTargetingSystemBase TargetingSystem;

    /// <summary>Handle of what the bullet homes in on</summary>
    [FieldOffset(0x1558)]
    [Source("69F7C0 looks the locked bullet or character up with it (6991F0)")]
    public ulong ShootTargetHandle;

    /// <summary>Lock-on point the bullet homes in on; 0 for none</summary>
    [FieldOffset(0x1560)]
    [Source("682A00 copies it with the target and counts UserCount up; 684CB0 takes Position and IsLockable from it")]
    public LockOnPoint* ShootTargetPoint;
}
