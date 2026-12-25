using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletManagerImp. Its size isn't known: the struct ends at the last field found. Holds every live bullet, bullet emitter and bullet field, their pools, and the network messages about them</summary>
[GameClass("CS::CSBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x278)]
public unsafe struct CSBulletManager
{
    /// <summary>Pool of 128 bullet instances; more are allocated one by one when it runs out</summary>
    [FieldOffset(0x0)]
    [Source("constructor 3A10E0 allocates 128 entries of E30")]
    public nint BulletPool;

    /// <summary>First live bullet</summary>
    [FieldOffset(0x8)]
    [Source("3A8ED0 walks it over +E18")]
    public CSBulletIns* FirstBullet;

    /// <summary>First unused bullet of the pool</summary>
    [FieldOffset(0x10)]
    [Source("3A7C20 takes the next bullet here")]
    public CSBulletIns* FirstFreeBullet;

    /// <summary>Live bullets allocated beyond the pool, at most 128</summary>
    [FieldOffset(0x18)]
    [Source("3A7C20 counts up when the pool is empty, the free decrements")]
    public int ExtraBulletCount;

    /// <summary>Running number that gives each extra bullet its handle</summary>
    [FieldOffset(0x1C)]
    [Source("3A7C20 only ever counts up, used in the handle")]
    public int ExtraBulletCounter;

    /// <summary>Pool of 64 bullet emitters</summary>
    [FieldOffset(0x20)]
    [Source("constructor 3A10E0 allocates 64 entries of 9D0")]
    public nint EmitterPool;

    /// <summary>First live emitter</summary>
    [FieldOffset(0x28)]
    [Source("walked over +998")]
    public nint FirstEmitter;

    /// <summary>First unused emitter of the pool</summary>
    [FieldOffset(0x30)]
    [Source("taken when an emitter is created")]
    public nint FirstFreeEmitter;

    /// <summary>Live emitters allocated beyond the pool</summary>
    [FieldOffset(0x38)]
    [Source("counts emitters allocated when the pool is empty")]
    public int ExtraEmitterCount;

    /// <summary>Running number that gives each extra emitter its own handle</summary>
    [FieldOffset(0x3C)]
    [Source("3A7CC0 only ever counts up when the emitter pool is empty and uses it in the handle")]
    public int ExtraEmitterCounter;

    /// <summary>Pool of 4 per-owner hit SFX sets</summary>
    [FieldOffset(0x40)]
    [Source("constructor 3A10E0 allocates 4 entries of 4220")]
    public nint HitSfxPool;

    /// <summary>First per-owner hit SFX set in use</summary>
    [FieldOffset(0x48)]
    [Source("list walked over +4218")]
    public BulletHitSfxSet* FirstHitSfxSet;

    /// <summary>First unused hit SFX set</summary>
    [FieldOffset(0x50)]
    [Source("taken when a new owner needs a set")]
    public BulletHitSfxSet* FirstFreeHitSfxSet;

    /// <summary>Hit SFX sets allocated beyond the pool, at most 28</summary>
    [FieldOffset(0x58)]
    [Source("counts sets allocated when the pool is empty, capped at 1C hex")]
    public int ExtraHitSfxSetCount;

    /// <summary>Running number that gives each extra hit SFX set its own handle</summary>
    [FieldOffset(0x5C)]
    [Source("3A3BD0 only ever counts up when the pool of sets is empty")]
    public int ExtraHitSfxSetCounter;

    /// <summary>Game camera handed to the emitters</summary>
    [FieldOffset(0x60)]
    [Source("B014E0 sets it each frame from the same object that 3B11D0 updates; copied to each emitter")]
    public CSCamera* Camera;

    /// <summary>Turns off the fields that Bullet.attachEffectType creates (push, flare redirect, erase, absorb, remote detonate)</summary>
    [FieldOffset(0x68)]
    [Source("3A2860 and 3A4DF0 return at once when set")]
    public bool DisableBulletFields;

    /// <summary>First active bullet field (from Bullet.attachEffectType)</summary>
    [FieldOffset(0x70)]
    [Source("3A4DF0 walks the list")]
    public BulletField* FirstBulletField;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp; nop.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Memory source of the emitter messages</summary>
    [FieldOffset(0x80)]
    [Source("destructor 3A1E10 frees the list behind it; 3AB2E0 grows it")]
    public nint EmitterSyncAllocator;

    /// <summary>Start of the emitter messages waiting to be sent to other players</summary>
    [FieldOffset(0x88)]
    [Source("elements of C0 sent as packet 3F")]
    public nint EmitterSyncBegin;

    /// <summary>End of the emitter messages to send</summary>
    [FieldOffset(0x90)]
    [Source("elements of C0 sent as packet 3F")]
    public nint EmitterSyncEnd;

    /// <summary>End of the memory reserved for the emitter messages</summary>
    [FieldOffset(0x98)]
    [Source("3AB2E0 compares EmitterSyncEnd with it and grows the list")]
    public nint EmitterSyncCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Memory source of the destroyed emitter IDs</summary>
    [FieldOffset(0xA8)]
    [Source("destructor 3A1E10 frees EmitterDestroySyncBegin with it")]
    public nint EmitterDestroySyncAllocator;

    /// <summary>Start of the IDs of destroyed emitters to tell other players about</summary>
    [FieldOffset(0xB0)]
    [Source("elements of 4 (emitter ID) sent as packet 3B")]
    public nint EmitterDestroySyncBegin;

    /// <summary>End of the destroyed emitter IDs to send</summary>
    [FieldOffset(0xB8)]
    [Source("elements of 4 sent as packet 3B")]
    public nint EmitterDestroySyncEnd;

    /// <summary>End of the memory reserved for the destroyed emitter IDs</summary>
    [FieldOffset(0xC0)]
    [Source("3A44C0 compares EmitterDestroySyncEnd with it")]
    public nint EmitterDestroySyncCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 10 of CS::CSBulletManagerImp; nop.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Memory source of the received bullet creation messages</summary>
    [FieldOffset(0xD0)]
    [Source("destructor 3A1E10 frees the list behind it")]
    public nint ReceivedShotsAllocator;

    /// <summary>Start of the bullet creation messages received from other players</summary>
    [FieldOffset(0xD8)]
    [Source("elements of F0 read from packet 40")]
    public nint ReceivedShotsBegin;

    /// <summary>End of the received bullet creation messages</summary>
    [FieldOffset(0xE0)]
    [Source("elements of F0 read from packet 40")]
    public nint ReceivedShotsEnd;

    /// <summary>End of the memory reserved for the received bullet creation messages</summary>
    [FieldOffset(0xE8)]
    [Source("destructor 3A1E10 clears it beside the begin and end")]
    public nint ReceivedShotsCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp; nop.</summary>
    [FieldOffset(0xF0)]
    public uint Unk_F0;

    /// <summary>Memory source of the homing target changes to send</summary>
    [FieldOffset(0xF8)]
    [Source("destructor 3A1E10 frees the list behind it")]
    public nint TargetChangeSendAllocator;

    /// <summary>Start of the homing target changes to send</summary>
    [FieldOffset(0x100)]
    [Source("elements of 2C sent as packet 41")]
    public nint TargetChangeSendBegin;

    /// <summary>End of the homing target changes to send</summary>
    [FieldOffset(0x108)]
    [Source("elements of 2C sent as packet 41")]
    public nint TargetChangeSendEnd;

    /// <summary>End of the memory reserved for the homing target changes to send</summary>
    [FieldOffset(0x110)]
    [Source("3AB3B0 compares TargetChangeSendEnd with it")]
    public nint TargetChangeSendCapacityEnd;

    /// <summary>Memory source of the homing target changes to apply</summary>
    [FieldOffset(0x120)]
    [Source("destructor 3A1E10 frees the list behind it")]
    public nint TargetChangeReceivedAllocator;

    /// <summary>Start of the homing target changes to apply, both from this game and from other players</summary>
    [FieldOffset(0x128)]
    [Source("3A23E0 copies the changes of this game in, 3A7D60 adds the received ones, 3A3CD0 searches it with the bullet's IDs")]
    public nint TargetChangeReceivedBegin;

    /// <summary>End of the homing target changes to apply</summary>
    [FieldOffset(0x130)]
    [Source("3A3CD0 searches it with the bullet's IDs")]
    public nint TargetChangeReceivedEnd;

    /// <summary>End of the memory reserved for the homing target changes to apply</summary>
    [FieldOffset(0x138)]
    [Source("3AB450 compares TargetChangeReceivedEnd with it")]
    public nint TargetChangeReceivedCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Memory source of the bullet hit messages</summary>
    [FieldOffset(0x148)]
    [Source("destructor 3A1E10 frees the list behind it")]
    public nint HitSyncAllocator;

    /// <summary>Start of the bullet hit messages to send</summary>
    [FieldOffset(0x150)]
    [Source("elements of 70 sent as packet 3E")]
    public nint HitSyncBegin;

    /// <summary>End of the bullet hit messages to send</summary>
    [FieldOffset(0x158)]
    [Source("elements of 70 sent as packet 3E")]
    public nint HitSyncEnd;

    /// <summary>End of the memory reserved for the bullet hit messages</summary>
    [FieldOffset(0x160)]
    [Source("destructor 3A1E10 clears it beside the begin and end")]
    public nint HitSyncCapacityEnd;

    /// <summary>Memory source of CreateLimitGroups</summary>
    [FieldOffset(0x168)]
    [Source("38A310 and 38A0F0 receive the map from here on and read its head node at +8")]
    public nint CreateLimitGroupsAllocator;

    /// <summary>Head node of the map from Bullet.createLimitGroupId to the IDs of its live emitters</summary>
    [FieldOffset(0x170)]
    [Source("38A310 checks BulletCreateLimitParam.limitNum_byGroup against the entry of a group, 38A0F0 adds an emitter and 38A020 removes one")]
    public nint CreateLimitGroups;

    /// <summary>Memory source of LimitedHitSfx</summary>
    [FieldOffset(0x180)]
    [Source("destructor 3A1E10 frees the list behind it")]
    public nint LimitedHitSfxAllocator;

    /// <summary>Start of the list of hit SFX whose number is limited</summary>
    [FieldOffset(0x188)]
    [Source("3A29E0 walks entries of 420h bytes, each an SFX, and stops them")]
    public nint LimitedHitSfxBegin;

    /// <summary>End of the limited hit SFX</summary>
    [FieldOffset(0x190)]
    [Source("3AB4F0 builds a new SFX here and moves it on by 420h")]
    public nint LimitedHitSfxEnd;

    /// <summary>End of the memory for the limited hit SFX</summary>
    [FieldOffset(0x198)]
    [Source("3AB4F0 compares LimitedHitSfxEnd with it")]
    public nint LimitedHitSfxCapacityEnd;

    /// <summary>Homing target changes arrived this frame</summary>
    [FieldOffset(0x1A0)]
    [Source("3A7D60 clears it, then sets it on receipt")]
    public bool HasReceivedTargetChanges;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>Not named yet. Seen: passed as rdx to 38FA40; tested for 0; set to 0.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: passed as rdx to 396B00; tested for 0; set to 0.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Debug: draws the bullets</summary>
    [FieldOffset(0x1C0)]
    [Source("3966F0 draws each bullet when set")]
    public bool DebugDrawBullets;

    /// <summary>Not named yet. Seen: shufps CSBulletManager&lt;CS::CSBulletManagerImp&gt;+1C4; used in shufps with CSBulletManager&lt;CS::CSBulletManagerImp&gt;+1C4.</summary>
    [FieldOffset(0x1C4)]
    public float Unk_1C4;

    /// <summary>Debug: multiplier on the gravity damper of every bullet</summary>
    [FieldOffset(0x1C8)]
    [Source("39AC30 multiplies the bullet's gravity damper by it")]
    public float DebugGravityDamperRate;

    /// <summary>Frames since the peak counters were last reset (every 30 frames)</summary>
    [FieldOffset(0x1CC)]
    [Source("peaks reset when it reaches 30")]
    public int DebugPeakFrameCount;

    /// <summary>Pool emitters in use</summary>
    [FieldOffset(0x1D0)]
    [Source("written each frame from the pool")]
    public int DebugEmitterCount;

    /// <summary>Most emitters in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1D4)]
    [Source("maximum of +1D0 plus +38")]
    public int DebugEmitterPeak;

    /// <summary>Pool bullets in use</summary>
    [FieldOffset(0x1D8)]
    [Source("written each frame from the pool")]
    public int DebugBulletCount;

    /// <summary>Most bullets in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1DC)]
    [Source("maximum of +1D8 plus +18")]
    public int DebugBulletPeak;

    /// <summary>Debug: BulletParam ID that the debug shots and trajectories use</summary>
    [FieldOffset(0x1E0)]
    [Source("row ID given to the BulletParam lookup by the debug shot")]
    public int DebugBulletId;

    /// <summary>BulletParam ID of the last frame</summary>
    [FieldOffset(0x1E4)]
    [Source("compared with +1E0 to notice a change")]
    public int DebugPreviousBulletId;

    /// <summary>Debug: draws the navmesh points the bullet can reach</summary>
    [FieldOffset(0x1E8)]
    [Source("3A6910 fills the vector at +250, which is then drawn")]
    public bool DebugDrawReachablePoints;

    /// <summary>Debug: draws the trajectory in the set direction</summary>
    [FieldOffset(0x1E9)]
    [Source("draws the path along +220")]
    public bool DebugDrawTrajectoryAhead;

    /// <summary>Debug: draws the trajectory to the player</summary>
    [FieldOffset(0x1EA)]
    [Source("draws the path to the main player")]
    public bool DebugDrawTrajectoryToPlayer;

    /// <summary>Debug: draws the trajectory to the target point</summary>
    [FieldOffset(0x1EB)]
    [Source("draws the path to +240")]
    public bool DebugDrawTrajectoryToTarget;

    /// <summary>Debug: keeps shooting in the set direction</summary>
    [FieldOffset(0x1EC)]
    [Source("fires along +220 at each interval")]
    public bool DebugShootAhead;

    /// <summary>Debug: keeps shooting at the player</summary>
    [FieldOffset(0x1ED)]
    [Source("fires at the main player at each interval")]
    public bool DebugShootAtPlayer;

    /// <summary>Debug: keeps shooting at the target point</summary>
    [FieldOffset(0x1EE)]
    [Source("fires at +240 at each interval")]
    public bool DebugShootAtTarget;

    /// <summary>Debug: draws the shot origin and direction</summary>
    [FieldOffset(0x1EF)]
    [Source("draws +230 and the direction")]
    public bool DebugDrawOrigin;

    /// <summary>Debug: draws the target point</summary>
    [FieldOffset(0x1F0)]
    [Source("draws +240")]
    public bool DebugDrawTarget;

    /// <summary>Debug: time between shots, in seconds</summary>
    [FieldOffset(0x1F4)]
    [Source("3A8FF0 fires when +1F8 passes it, 2 by default")]
    public float DebugShotInterval;

    /// <summary>Debug: time since the last shot, in seconds</summary>
    [FieldOffset(0x1F8)]
    [Source("3A8FF0 counts it up and sets it to 0 when it passes +1F4")]
    public float DebugShotTimer;

    /// <summary>Debug: where the shots start and which way they go</summary>
    [FieldOffset(0x200)]
    [Source("forward read at +220, position at +230")]
    public Matrix4x4 DebugShotTransform;

    /// <summary>Debug: target point</summary>
    [FieldOffset(0x240)]
    [Source("target of the 1EB, 1EE and 1F0 options")]
    public Vector4 DebugTargetPosition;

    /// <summary>Memory source of the reachable points</summary>
    [FieldOffset(0x250)]
    [Source("3A6910 fills the list behind it, destructor 3A1E10 frees it")]
    public nint DebugReachablePointsAllocator;

    /// <summary>Start of the reachable points found for +1E8</summary>
    [FieldOffset(0x258)]
    [Source("3A6910 fills it")]
    public nint DebugReachablePointsBegin;

    /// <summary>End of the reachable points</summary>
    [FieldOffset(0x260)]
    [Source("3A6910 fills it")]
    public nint DebugReachablePointsEnd;

    /// <summary>End of the memory reserved for the reachable points</summary>
    [FieldOffset(0x268)]
    [Source("3AB620 sets it with the begin and end")]
    public nint DebugReachableCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x270)]
    public byte Unk_270;

    /// <summary>Debug: time left before the reachable points are worked out again, in seconds</summary>
    [FieldOffset(0x274)]
    [Source("set to 1 when +1E0 changes, 3A6910 runs when it has run out")]
    public float DebugReachableTimer;
}
