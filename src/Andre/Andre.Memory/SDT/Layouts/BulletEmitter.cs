using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x28. It has no vtable, so the game doesn't tell its name. Fires the bullets of one shot: Bullet.numShoot at a time, every Bullet.shootInterval seconds</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x888)]
public unsafe struct BulletEmitter
{
    /// <summary>Number of the emitter; changes each time its place in the pool is used again</summary>
    [FieldOffset(0x0)]
    [Source("B08CA0 makes a new one each time the emitter is freed")]
    public uint Handle;

    /// <summary>Handles of its bullets that still fly; the first LiveBulletCount are used</summary>
    [FieldOffset(0x4)]
    [Source("B0D5E0 stores the handle of each new bullet here, B09020 reads it by number")]
    public fixed uint LiveBulletHandles[99];

    /// <summary>Bullets of this emitter that still fly, at most 98</summary>
    [FieldOffset(0x190)]
    [Source("B0D5E0 counts up and stops at 98")]
    public uint LiveBulletCount;

    /// <summary>Bullets fired so far</summary>
    [FieldOffset(0x194)]
    [Source("B0D5E0 counts every bullet")]
    public int FiredBulletCount;

    /// <summary>The emitter is in use</summary>
    [FieldOffset(0x198)]
    [Source("B09C20's caller B1F390 updates only emitters with it, B08CA0 clears it")]
    public bool IsActive;

    /// <summary>Fires in this update; it must be set again before each update to keep firing, and when it is off and no bullet is left the emitter is freed</summary>
    [FieldOffset(0x199)]
    [Source("B1A960 sets it at the start and B1A550 again; B09C20 fires only while it is set and clears it at the end of each update")]
    public bool IsFiring;

    /// <summary>The first round was fired; the rounds after it cost resources again</summary>
    [FieldOffset(0x19A)]
    [Source("B0D5E0 sets it after the first round, and takes the cost of MagicId through B0A660 for each round from then on")]
    public bool HasFired;

    /// <summary>BehaviorParam row the shot came from</summary>
    [FieldOffset(0x1A0)]
    [Source("B071D0 copies it to CSBulletIns.BehaviorParamId with the rest of the launch settings")]
    public int BehaviorParamId;

    /// <summary>Bullet param ID of the bullets it fires</summary>
    [FieldOffset(0x1A4)]
    [Source("B09540 looks the Bullet row up with it")]
    public int BulletId;

    /// <summary>Dummy poly of the shooter the bullets come from, or -1</summary>
    [FieldOffset(0x1A8)]
    [Source("B090F0 takes the muzzle position from this dummy poly of the shooter")]
    public int DummyPolyId;

    /// <summary>Handle of the character that fires</summary>
    [FieldOffset(0x1AC)]
    [Source("B0A660 and B0C590 find the shooter with A4A050")]
    public uint ShooterHandle;

    /// <summary>Magic ID that is cast, or -1</summary>
    [FieldOffset(0x1B4)]
    [Source("B0D5E0 hands it to B0A660, which looks the Magic row up and takes the cost for every round after the first")]
    public int MagicId;

    /// <summary>Not named yet. Seen: passed as r8 to B0A660.</summary>
    [FieldOffset(0x1B8)]
    public uint Unk_1B8;

    /// <summary>EquipParamGoods ID of the item that is used, or -1</summary>
    [FieldOffset(0x1BC)]
    [Source("copied into CSBulletIns.GoodsId, same offset of the launch settings")]
    public int GoodsId;

    /// <summary>EquipParamWeapon ID the shot counts as fired with</summary>
    [FieldOffset(0x2F4)]
    [Source("B07820 looks EquipParamWeapon.bowDistRate up with it through 842BA0, after EquipParamGoods.refVirtualWepId took its place for an item")]
    public int WeaponId;

    [FieldOffset(0x2FC)]
    public Vector4 Unk_2FC;

    /// <summary>Handle of what the bullets home in on, or -1</summary>
    [FieldOffset(0x310)]
    [Source("same block as CSBulletIns +C20; B0E460 resolves it")]
    public uint TargetHandle;

    /// <summary>Lock-on point the bullets home in on, or null</summary>
    [FieldOffset(0x318)]
    [Source("same block as CSBulletIns +C28")]
    public LockOnPoint* TargetLockOnPoint;

    /// <summary>Offset from the target, in the target's own directions, before the random part</summary>
    [FieldOffset(0x320)]
    [Source("same block as CSBulletIns +C30; B0E300 adds a random part from Bullet.hormingOffsetRange to each bullet's own copy")]
    public Vector4 TargetOffset;

    /// <summary>Fixed place the bullets home in on</summary>
    [FieldOffset(0x330)]
    [Source("same block as CSBulletIns +C40")]
    public Vector4 TargetPosition;

    /// <summary>What the bullets home in on, with the same values as CSBulletIns.TargetKind</summary>
    [FieldOffset(0x340)]
    [Source("same block as CSBulletIns +C50; B0ACF0 treats 4, a place in the map, apart")]
    public int TargetKind;

    /// <summary>Dummy poly of the target to home in on, or -1</summary>
    [FieldOffset(0x344)]
    [Source("same block as CSBulletIns +C54")]
    public int TargetDummyPolyId;

    /// <summary>How the muzzle of the shooter is worked out for the shot</summary>
    [FieldOffset(0x350)]
    [Source("B090F0 passes it to 9F0E00, which works out the muzzle of a shooter")]
    public int ShotIkMode;

    /// <summary>The shot starts at the shooter's dummy poly and is aimed at the target from there</summary>
    [FieldOffset(0x355)]
    [Source("B090F0 takes the dummy poly's place and aims from there at the target when it is set")]
    public bool ShootsFromDummyPoly;

    /// <summary>The shot starts at LaunchTransform instead of a dummy poly</summary>
    [FieldOffset(0x357)]
    [Source("B090F0 takes +7B0 as it is and only turns it to the target when it is set")]
    public bool UsesLaunchTransform;

    /// <summary>Its bullets use OverrideSpeed</summary>
    [FieldOffset(0x7A0)]
    [Source("copied into CSBulletIns.IsSpeedOverridden by B071D0")]
    public bool IsSpeedOverridden;

    /// <summary>Launch speed used in place of the param value, in metres per second</summary>
    [FieldOffset(0x7A4)]
    [Source("copied into CSBulletIns.OverrideSpeed by B071D0")]
    public float OverrideSpeed;

    /// <summary>Launch speed handed to the next bullet, in metres per second</summary>
    [FieldOffset(0x7A8)]
    [Source("B0C900 stores the speed it worked out for this shot")]
    public float RequestedSpeed;

    /// <summary>Distance, in metres, up to which its bullets fly with their in-range gravity and acceleration</summary>
    [FieldOffset(0x7AC)]
    [Source("B07820 makes it from Bullet.dist, the weapon's bowDistRate and the shooter's SpEffects; B090F0 aims with it")]
    public float EffectiveRange;

    /// <summary>Where the shot starts and which way it points, as three rows of four</summary>
    [FieldOffset(0x7B0)]
    [Source("B090F0 starts from it and takes the forward direction at +7B8, +7C8 and +7D8")]
    public fixed float LaunchTransform[12];

    /// <summary>Place around which bullets with a random start point are created, as three rows of four</summary>
    [FieldOffset(0x7E0)]
    [Source("B0B1E0 spreads the start point around it by Bullet.randomCreateRadius when there is no shooter")]
    public fixed float AreaTransform[12];

    /// <summary>ID that names the emitter in network messages, or -1</summary>
    [FieldOffset(0x810)]
    [Source("B1E250 and B1E380 find the emitter of a network message with it")]
    public int SyncId;

    /// <summary>How long SharedHitRecord remembers a hit, in seconds</summary>
    [FieldOffset(0x830)]
    [Source("B09990 takes Bullet.dmgHitRecordLifeTime when it is 0 or less and hands it to 995E70")]
    public float SharedHitRecordLifeTime;

    /// <summary>List of what was already hit, shared by all its bullets</summary>
    [FieldOffset(0x838)]
    [Source("B09990 creates it when Bullet.isUseSharedHitList or Bullet.attachEffectType is set")]
    public DmgHitRecord* SharedHitRecord;

    /// <summary>Lock-on point the shot is aimed at, or null</summary>
    [FieldOffset(0x840)]
    [Source("B090F0 aims the shot at this point's position when it is set")]
    public LockOnPoint* AimLockOnPoint;

    /// <summary>Its bullets may look for targets on their own</summary>
    [FieldOffset(0x848)]
    [Source("copied into CSBulletIns.CanSearchTargets by B071D0")]
    public bool CanSearchTargets;

    /// <summary>Seconds until the next round</summary>
    [FieldOffset(0x850)]
    [Source("B09C20 counts it down and adds Bullet.shootInterval")]
    public float NextRoundTimer;

    /// <summary>Next emitter in the list</summary>
    [FieldOffset(0x858)]
    [Source("B1A960 follows it")]
    public BulletEmitter* Next;

    /// <summary>Random number generator of the emitter; it is stored here, this is not a pointer</summary>
    [FieldOffset(0x860)]
    [Source("B0C590 and B09DB0 draw from it")]
    public nint Random;

    /// <summary>Game camera</summary>
    [FieldOffset(0x878)]
    [Source("B1F390 copies it from the bullet manager each frame")]
    public nint Camera;

    /// <summary>Debug: menu of the emitter</summary>
    [FieldOffset(0x880)]
    [Source("B08F30 makes it, B08EF0 frees it")]
    public nint DebugMenu;
}
