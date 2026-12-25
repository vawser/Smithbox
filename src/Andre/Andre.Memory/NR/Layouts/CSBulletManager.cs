using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletManagerImp. Its size isn't known: the struct ends at the last field found. Holds every live bullet, bullet emitter and bullet field, their pools, and the network messages about them</summary>
[GameClass("CS::CSBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSBulletManager
{
    /// <summary>Pool of 128 bullet instances; more are allocated one by one when it runs out</summary>
    [FieldOffset(0x0)]
    [Source("destructor 3595B0 frees 128 entries of 630")]
    public nint BulletPool;

    /// <summary>First live bullet</summary>
    [FieldOffset(0x8)]
    [Source("functions 35CDA0 and 3595B0 walk it over +618")]
    public CSBulletIns* FirstBullet;

    /// <summary>First unused bullet of the pool</summary>
    [FieldOffset(0x10)]
    [Source("35FBE0 takes the next bullet here")]
    public CSBulletIns* FirstFreeBullet;

    /// <summary>Live bullets allocated beyond the pool, at most 128</summary>
    [FieldOffset(0x18)]
    [Source("35FBE0 counts up when the pool is empty, 35CDA0 counts down when it frees one")]
    public int ExtraBulletCount;

    /// <summary>Running number that gives each extra bullet its handle</summary>
    [FieldOffset(0x1C)]
    [Source("35FBE0 only ever counts up, used in the handle")]
    public int ExtraBulletCounter;

    /// <summary>Pool of 64 bullet emitters</summary>
    [FieldOffset(0x20)]
    [Source("destructor 3595B0 frees 64 entries of 5A0")]
    public nint EmitterPool;

    /// <summary>First live emitter</summary>
    [FieldOffset(0x28)]
    [Source("functions 35CDA0 and 361890 walk it over +568")]
    public BulletEmitter* FirstEmitter;

    /// <summary>First unused emitter of the pool</summary>
    [FieldOffset(0x30)]
    [Source("function 35DA70 takes one, 35CDA0 puts one back")]
    public BulletEmitter* FirstFreeEmitter;

    /// <summary>Live emitters allocated beyond the pool, at most 192</summary>
    [FieldOffset(0x38)]
    [Source("function 35DA70 counts emitters allocated when the pool is empty and stops at C0 hex")]
    public int ExtraEmitterCount;

    /// <summary>Running number that gives each extra emitter its handle</summary>
    [FieldOffset(0x3C)]
    [Source("function 35DA70 only ever counts up and uses it in the handle")]
    public int ExtraEmitterCounter;

    /// <summary>Pool of per-owner hit SFX sets</summary>
    [FieldOffset(0x40)]
    [Source("destructor 3595B0 frees entries of 98")]
    public nint HitSfxPool;

    /// <summary>First per-owner hit SFX set in use</summary>
    [FieldOffset(0x48)]
    [Source("functions 35CDA0 and 35B9A0 walk it over +90")]
    public BulletHitSfxSet* FirstHitSfxSet;

    /// <summary>First unused hit SFX set</summary>
    [FieldOffset(0x50)]
    [Source("function 35B9A0 takes one for a new owner, 35CDA0 puts one back")]
    public BulletHitSfxSet* FirstFreeHitSfxSet;

    /// <summary>Hit SFX sets allocated beyond the pool, at most 28</summary>
    [FieldOffset(0x58)]
    [Source("function 35B9A0 counts sets allocated when the pool is empty, capped at 1C hex")]
    public int ExtraHitSfxSetCount;

    /// <summary>Running number that gives each extra hit SFX set its own handle</summary>
    [FieldOffset(0x5C)]
    [Source("35B9A0 only ever counts up when the pool of sets is empty")]
    public int ExtraHitSfxSetCounter;

    /// <summary>Game camera handed to the emitters</summary>
    [FieldOffset(0x60)]
    [Source("function 35CDA0 copies it to each emitter; C3A610 writes it")]
    public nint Camera;

    /// <summary>Turns off the fields that Bullet.attachEffectType creates (push, flare redirect, erase)</summary>
    [FieldOffset(0x68)]
    [Source("functions 359C80 and 35CDA0 skip the fields when it is set")]
    public bool DisableBulletFields;

    /// <summary>First active bullet field (from Bullet.attachEffectType)</summary>
    [FieldOffset(0x70)]
    [Source("functions 361320 and 359C80 walk the list")]
    public BulletField* FirstBulletField;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Memory source of the emitter messages</summary>
    [FieldOffset(0x80)]
    [Source("destructor 3595B0 frees EmitterSyncBegin with it")]
    public nint EmitterSyncAllocator;

    /// <summary>Start of the emitter messages waiting to be sent to other players</summary>
    [FieldOffset(0x88)]
    [Source("function 361890 sends elements of C0 as packet 3F")]
    public nint EmitterSyncBegin;

    /// <summary>End of the emitter messages to send</summary>
    [FieldOffset(0x90)]
    [Source("function 361890 sends elements of C0 as packet 3F")]
    public nint EmitterSyncEnd;

    /// <summary>End of the memory reserved for the emitter messages</summary>
    [FieldOffset(0x98)]
    [Source("functions 35A2F0 and 35F190 compare EmitterSyncEnd with it")]
    public nint EmitterSyncCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Memory source of the destroyed emitter IDs</summary>
    [FieldOffset(0xA8)]
    [Source("destructor 3595B0 frees EmitterDestroySyncBegin with it")]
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
    [Source("function 35B6D0 compares EmitterDestroySyncEnd with it")]
    public nint EmitterDestroySyncCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Memory source of the homing target changes to send</summary>
    [FieldOffset(0xD0)]
    [Source("3577C0 grows the list behind it, destructor 3595B0 frees it")]
    public nint TargetChangeSendAllocator;

    /// <summary>Start of the homing target changes to send</summary>
    [FieldOffset(0xD8)]
    [Source("function 35FC70 sends elements of 2C as packet 41")]
    public nint TargetChangeSendBegin;

    /// <summary>End of the homing target changes to send</summary>
    [FieldOffset(0xE0)]
    [Source("function 35C5F0 adds elements of 2C, 35FC70 sends them as packet 41")]
    public nint TargetChangeSendEnd;

    /// <summary>End of the memory reserved for the homing target changes to send</summary>
    [FieldOffset(0xE8)]
    [Source("function 35C5F0 compares TargetChangeSendEnd with it")]
    public nint TargetChangeSendCapacityEnd;

    /// <summary>Memory source of the homing target changes to apply</summary>
    [FieldOffset(0xF8)]
    [Source("356220 grows the list behind it, destructor 3595B0 frees it")]
    public nint TargetChangeReceivedAllocator;

    /// <summary>Start of the homing target changes to apply, both from this game and from other players</summary>
    [FieldOffset(0x100)]
    [Source("function 35FC70 copies the changes of this game in and adds the received ones; 35BA90 searches it with the bullet's IDs")]
    public nint TargetChangeReceivedBegin;

    /// <summary>End of the homing target changes to apply</summary>
    [FieldOffset(0x108)]
    [Source("function 35BA90 searches up to it with the bullet's IDs")]
    public nint TargetChangeReceivedEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of CS::CSBulletManagerImp.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Memory source of the bullet hit messages</summary>
    [FieldOffset(0x120)]
    [Source("destructor 3595B0 frees HitSyncBegin with it")]
    public nint HitSyncAllocator;

    /// <summary>Start of the bullet hit messages to send</summary>
    [FieldOffset(0x128)]
    [Source("function 35FC70 sends elements of 70 as packet 3E")]
    public nint HitSyncBegin;

    /// <summary>End of the bullet hit messages to send</summary>
    [FieldOffset(0x130)]
    [Source("function 35CBD0 adds elements of 70, 35FC70 sends them as packet 3E")]
    public nint HitSyncEnd;

    /// <summary>End of the memory reserved for the bullet hit messages</summary>
    [FieldOffset(0x138)]
    [Source("function 35CBD0 compares HitSyncEnd with it")]
    public nint HitSyncCapacityEnd;

    /// <summary>Memory source of CreateLimitGroups</summary>
    [FieldOffset(0x140)]
    [Source("first member of the map whose head node is CreateLimitGroups; 33A620 frees entries with it")]
    public nint CreateLimitGroupsAllocator;

    /// <summary>Head node of the map from Bullet.createLimitGroupId to the IDs of its live emitters</summary>
    [FieldOffset(0x148)]
    [Source("functions 33A780 and 33A620 add and remove an emitter's ID under the group that 33F3E0 reads from Bullet.createLimitGroupId")]
    public nint CreateLimitGroups;

    /// <summary>Memory source of LimitedHitSfxBegin</summary>
    [FieldOffset(0x158)]
    [Source("destructor 3595B0 frees LimitedHitSfxBegin with it")]
    public nint LimitedHitSfxAllocator;

    /// <summary>Start of the list of live hit SFX with ID 302022; their number is limited, so a new one ends the oldest</summary>
    [FieldOffset(0x160)]
    [Source("function 359DE0 keeps the hit SFX here when the param's sfxId_Hit is 302022 (called by 3530F0); when the list is full it stops the first one and moves the others down")]
    public nint LimitedHitSfxBegin;

    /// <summary>End of the limited hit SFX</summary>
    [FieldOffset(0x168)]
    [Source("function 359DE0 adds one pointer for each SFX")]
    public nint LimitedHitSfxEnd;

    /// <summary>End of the memory for the limited hit SFX</summary>
    [FieldOffset(0x170)]
    [Source("function 359DE0 makes room when the list is full")]
    public nint LimitedHitSfxCapacityEnd;

    /// <summary>Homing target changes arrived this frame</summary>
    [FieldOffset(0x178)]
    [Source("35FC70 clears it, then sets it on receipt")]
    public bool HasReceivedTargetChanges;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: passed as rdx to 342BB0; tested for 0; set to 0.</summary>
    [FieldOffset(0x188)]
    public ulong Unk_188;

    /// <summary>Not named yet. Seen: passed as rdx to 34B7E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Debug: draws the bullets</summary>
    [FieldOffset(0x198)]
    [Source("function 35CDA0 draws each bullet (34B140) when set")]
    public bool DebugDrawBullets;

    /// <summary>Not named yet. Seen: used in shufps with CSBulletManager&lt;CS::CSBulletManagerImp&gt;+19C; shufps CSBulletManager&lt;CS::CSBulletManagerImp&gt;+19C.</summary>
    [FieldOffset(0x19C)]
    public float Unk_19C;

    /// <summary>Debug: multiplier on the gravity damper of every bullet</summary>
    [FieldOffset(0x1A0)]
    [Source("34FF00 multiplies the bullet's gravity damper by it")]
    public float DebugGravityDamperRate;

    /// <summary>Frames since the peak counters were last reset (every 30 frames)</summary>
    [FieldOffset(0x1A4)]
    [Source("function 3609C0 clears the peaks when it reaches 30")]
    public int DebugPeakFrameCount;

    /// <summary>Pool emitters in use</summary>
    [FieldOffset(0x1A8)]
    [Source("function 3609C0 counts the pool emitters in use each frame")]
    public int DebugEmitterCount;

    /// <summary>Most emitters in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1AC)]
    [Source("function 3609C0 keeps the largest DebugEmitterCount plus ExtraEmitterCount")]
    public int DebugEmitterPeak;

    /// <summary>Pool bullets in use</summary>
    [FieldOffset(0x1B0)]
    [Source("function 3609C0 counts the pool bullets in use each frame")]
    public int DebugBulletCount;

    /// <summary>Most bullets in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1B4)]
    [Source("function 3609C0 keeps the largest DebugBulletCount plus ExtraBulletCount")]
    public int DebugBulletPeak;

    /// <summary>Debug: BulletParam ID that the debug shots and trajectories use</summary>
    [FieldOffset(0x1B8)]
    [Source("row ID given to the BulletParam lookup by the debug shot")]
    public int DebugBulletId;

    /// <summary>BulletParam ID of the last frame</summary>
    [FieldOffset(0x1BC)]
    [Source("function 3609C0 compares it with DebugBulletId to notice a change")]
    public int DebugPreviousBulletId;

    /// <summary>Debug: draws the navmesh points the bullet can reach</summary>
    [FieldOffset(0x1C0)]
    [Source("function 35EC30 fills the list at 238, which is then drawn")]
    public bool DebugDrawReachablePoints;

    /// <summary>Debug: draws the trajectory in the set direction</summary>
    [FieldOffset(0x1C1)]
    [Source("function 35A5D0 draws the path along the direction at 200")]
    public bool DebugDrawTrajectoryAhead;

    /// <summary>Debug: draws the trajectory to the player</summary>
    [FieldOffset(0x1C2)]
    [Source("function 35A5D0 draws the path to the main player")]
    public bool DebugDrawTrajectoryToPlayer;

    /// <summary>Debug: draws the trajectory to the target point</summary>
    [FieldOffset(0x1C3)]
    [Source("function 35A5D0 draws the path to DebugTargetPosition")]
    public bool DebugDrawTrajectoryToTarget;

    /// <summary>Debug: keeps shooting in the set direction</summary>
    [FieldOffset(0x1C4)]
    [Source("function 3609C0 fires in the set direction at each interval")]
    public bool DebugShootAhead;

    /// <summary>Debug: keeps shooting at the player</summary>
    [FieldOffset(0x1C5)]
    [Source("function 3609C0 fires at the main player at each interval")]
    public bool DebugShootAtPlayer;

    /// <summary>Debug: keeps shooting at the target point</summary>
    [FieldOffset(0x1C6)]
    [Source("function 3609C0 fires at DebugTargetPosition at each interval")]
    public bool DebugShootAtTarget;

    /// <summary>Debug: draws the shot origin and direction</summary>
    [FieldOffset(0x1C7)]
    [Source("function 35A5D0 draws the point at 210 and the direction")]
    public bool DebugDrawOrigin;

    /// <summary>Debug: draws the target point</summary>
    [FieldOffset(0x1C8)]
    [Source("function 35A5D0 draws DebugTargetPosition")]
    public bool DebugDrawTarget;

    /// <summary>Debug: time between shots, in seconds</summary>
    [FieldOffset(0x1CC)]
    [Source("function 3609C0 fires when DebugShotTimer passes it")]
    public float DebugShotInterval;

    /// <summary>Debug: time since the last shot, in seconds</summary>
    [FieldOffset(0x1D0)]
    [Source("function 3609C0 counts it up and sets it to 0 when it passes DebugShotInterval")]
    public float DebugShotTimer;

    /// <summary>Debug: where the shots start and which way they go</summary>
    [FieldOffset(0x1E0)]
    [Source("function 35F190 hands the four rows to the shot; direction read at 200, position at 210")]
    public Matrix4x4 DebugShotTransform;

    /// <summary>Debug: target point</summary>
    [FieldOffset(0x220)]
    [Source("function 3609C0 shoots at it, 35A5D0 draws it")]
    public Vector4 DebugTargetPosition;

    /// <summary>Memory source of the reachable points</summary>
    [FieldOffset(0x230)]
    [Source("35EC30 fills the list behind it")]
    public nint DebugReachablePointsAllocator;

    /// <summary>Start of the reachable points found for DebugDrawReachablePoints</summary>
    [FieldOffset(0x238)]
    [Source("function 35EC30 fills it")]
    public nint DebugReachablePointsBegin;

    /// <summary>End of the reachable points</summary>
    [FieldOffset(0x240)]
    [Source("35EC30 fills it")]
    public nint DebugReachablePointsEnd;

    /// <summary>End of the memory reserved for the reachable points</summary>
    [FieldOffset(0x248)]
    [Source("function 35EC30 compares DebugReachablePointsEnd with it")]
    public nint DebugReachableCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x250)]
    public byte Unk_250;

    /// <summary>Debug: time left before the reachable points are worked out again, in seconds</summary>
    [FieldOffset(0x254)]
    [Source("function 3609C0 sets it to 1 when DebugBulletId changes, 35EC30 runs when it has run out")]
    public float DebugReachableTimer;
}
