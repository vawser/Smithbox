using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletManagerImp. Its size isn't known: the struct ends at the last field found. Holds every live bullet, bullet emitter and bullet field, their pools, and the network messages about them</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C6)]
public unsafe struct CSBulletManager
{
    /// <summary>Pool of 128 bullet instances; more are allocated one by one when it runs out</summary>
    [FieldOffset(0x0)]
    [Source("constructor B19290 allocates 128 entries of D30; B1F020 indexes it with the low byte of a handle")]
    public nint BulletPool;

    /// <summary>First live bullet</summary>
    [FieldOffset(0x8)]
    [Source("B1EDD0 walks it over +D18; B1D3A0 puts new bullets at the head")]
    public CSBulletIns* FirstBullet;

    /// <summary>First unused bullet of the pool</summary>
    [FieldOffset(0x10)]
    [Source("B1D3A0 takes the next bullet here")]
    public CSBulletIns* FirstFreeBullet;

    /// <summary>Live bullets allocated beyond the pool, at most 128</summary>
    [FieldOffset(0x18)]
    [Source("B1D3A0 counts up when the pool is empty, up to 80 hex")]
    public int ExtraBulletCount;

    /// <summary>Running number that gives each extra bullet its handle</summary>
    [FieldOffset(0x1C)]
    [Source("B1D3A0 only ever counts it up and builds the handle from it")]
    public int ExtraBulletCounter;

    /// <summary>Pool of 64 bullet emitters</summary>
    [FieldOffset(0x20)]
    [Source("constructor B19290 allocates 64 entries of 890")]
    public nint EmitterPool;

    /// <summary>First live emitter</summary>
    [FieldOffset(0x28)]
    [Source("B1A960 and B1F390 walk it over +858")]
    public BulletEmitter* FirstEmitter;

    /// <summary>First unused emitter of the pool</summary>
    [FieldOffset(0x30)]
    [Source("taken when an emitter is created")]
    public BulletEmitter* FirstFreeEmitter;

    /// <summary>Live emitters allocated beyond the pool, at most 192</summary>
    [FieldOffset(0x38)]
    [Source("counts emitters allocated when the pool is empty, up to C0 hex")]
    public int ExtraEmitterCount;

    /// <summary>Running number that gives each extra emitter its handle</summary>
    [FieldOffset(0x3C)]
    [Source("counted up for each extra emitter and used in its handle, like +1C")]
    public int ExtraEmitterCounter;

    /// <summary>Pool of 4 per-owner hit SFX sets</summary>
    [FieldOffset(0x40)]
    [Source("constructor B19290 allocates 4 entries of 4420")]
    public nint HitSfxPool;

    /// <summary>First per-owner hit SFX set in use</summary>
    [FieldOffset(0x48)]
    [Source("B1B230 walks it over +4418 for the owner's set")]
    public BulletHitSfxSet* FirstHitSfxSet;

    /// <summary>First unused hit SFX set</summary>
    [FieldOffset(0x50)]
    [Source("B1B230 takes it when an owner has no set yet")]
    public BulletHitSfxSet* FirstFreeHitSfxSet;

    /// <summary>Hit SFX sets allocated beyond the pool, at most 28</summary>
    [FieldOffset(0x58)]
    [Source("B1B230 counts sets allocated when the pool is empty, up to 1C hex")]
    public int ExtraHitSfxSetCount;

    /// <summary>Number of extra hit SFX sets created so far</summary>
    [FieldOffset(0x5C)]
    [Source("B1B230 counts it up for each extra set")]
    public int ExtraHitSfxSetCounter;

    /// <summary>Game camera handed to the emitters</summary>
    [FieldOffset(0x60)]
    [Source("A74CE0 stores the character camera of the map step here; B1F390 copies it to each emitter")]
    public nint Camera;

    /// <summary>Turns off the fields that Bullet.attachEffectType creates</summary>
    [FieldOffset(0x68)]
    [Source("debug menu B1C560, item アタッチシステム無効化 (turn the attach system off); B1A5A0 and B1C050 skip the fields when it is set")]
    public bool DisableBulletFields;

    /// <summary>First bullet field of the list, in use or not</summary>
    [FieldOffset(0x70)]
    [Source("B1A5A0 fills the first unused one, B1F020 applies them")]
    public BulletField* FirstBulletField;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::SprjBulletManagerImp; nop.</summary>
    [FieldOffset(0x78)]
    public uint Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B1D130.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Start of the emitter messages waiting to be sent to other players</summary>
    [FieldOffset(0x88)]
    [Source("vector of BULLET_SYNC_SETTING at +78, elements of E0; B1D600 sends them as packet 3F")]
    public nint EmitterSyncBegin;

    /// <summary>End of the emitter messages to send</summary>
    [FieldOffset(0x90)]
    [Source("end of the vector at +78")]
    public nint EmitterSyncEnd;

    /// <summary>End of the memory reserved for the emitter messages</summary>
    [FieldOffset(0x98)]
    [Source("capacity end of the vector at +78")]
    public nint EmitterSyncCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Start of the bullet creation messages received from other players</summary>
    [FieldOffset(0xB0)]
    [Source("vector of BULLET_INISYNC_SETTING at +A0, elements of 110; B1E5F0 fills it from packet 40, B1C200 creates the bullets")]
    public nint ReceivedShotsBegin;

    /// <summary>End of the received bullet creation messages</summary>
    [FieldOffset(0xB8)]
    [Source("end of the vector at +A0")]
    public nint ReceivedShotsEnd;

    /// <summary>End of the memory reserved for the received bullet creation messages</summary>
    [FieldOffset(0xC0)]
    [Source("capacity end of the vector at +A0")]
    public nint ReceivedShotsCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::SprjBulletManagerImp.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B1D200.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Start of the homing target changes to send</summary>
    [FieldOffset(0xD8)]
    [Source("vector of CHANGE_TARGET_REQ at +C8, elements of 24; B1BB50 adds, B1D600 sends packet 41")]
    public nint TargetChangeSendBegin;

    /// <summary>End of the homing target changes to send</summary>
    [FieldOffset(0xE0)]
    [Source("end of the vector at +C8")]
    public nint TargetChangeSendEnd;

    /// <summary>End of the memory reserved for the homing target changes to send</summary>
    [FieldOffset(0xE8)]
    [Source("capacity end of the vector at +C8")]
    public nint TargetChangeSendCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Start of the homing target changes to apply, from this game and from other players</summary>
    [FieldOffset(0x100)]
    [Source("vector of CHANGE_TARGET_REQ at +F0; B1A190 copies this game's changes in, B1EC00 adds the received ones, B1B3A0 searches it with the bullet's IDs")]
    public nint TargetChangeReceivedBegin;

    /// <summary>End of the homing target changes to apply</summary>
    [FieldOffset(0x108)]
    [Source("end of the vector at +F0")]
    public nint TargetChangeReceivedEnd;

    /// <summary>End of the memory reserved for the homing target changes to apply</summary>
    [FieldOffset(0x110)]
    [Source("capacity end of the vector at +F0")]
    public nint TargetChangeReceivedCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::SprjBulletManagerImp; passed as r8 to virtual 0 of NS_SPRJ::SprjBulletManagerImp.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B20120.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Start of the bullet hit messages to send</summary>
    [FieldOffset(0x128)]
    [Source("vector of BULLET_ON_HIT_SYNC_INFO at +118; B1BF90 adds, B1E380 applies packet 3E")]
    public nint HitSyncBegin;

    /// <summary>End of the bullet hit messages to send</summary>
    [FieldOffset(0x130)]
    [Source("end of the vector at +118")]
    public nint HitSyncEnd;

    /// <summary>End of the memory reserved for the bullet hit messages</summary>
    [FieldOffset(0x138)]
    [Source("capacity end of the vector at +118")]
    public nint HitSyncCapacityEnd;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 0 of NS_SPRJ::SprjBulletManagerImp; passed as r8 to virtual 0 of NS_SPRJ::SprjBulletManagerImp.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B1CF00.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Start of the IDs of destroyed emitters to tell other players about</summary>
    [FieldOffset(0x150)]
    [Source("vector of BULLET_EMITTER_DESTROY_SYNC_INFO at +140, elements of 4; B1A960 adds, B1E250 applies")]
    public nint EmitterDestroySyncBegin;

    /// <summary>End of the destroyed emitter IDs to send</summary>
    [FieldOffset(0x158)]
    [Source("end of the vector at +140")]
    public nint EmitterDestroySyncEnd;

    /// <summary>End of the memory reserved for the destroyed emitter IDs</summary>
    [FieldOffset(0x160)]
    [Source("capacity end of the vector at +140")]
    public nint EmitterDestroySyncCapacityEnd;

    /// <summary>Tree of the create-limit groups in use, each with the handles of the emitters that count towards its BulletCreateLimitParam limit</summary>
    [FieldOffset(0x170)]
    [Source("constructor B03CB0 makes the tree through B044D0; B04320 finds a group in it and compares its emitters with BulletCreateLimitParam.limitNum_byGroup; B03F10 takes an emitter out")]
    public nint CreateLimitGroups;

    /// <summary>Number of groups in CreateLimitGroups</summary>
    [FieldOffset(0x178)]
    [Source("B03100 and B033C0 add one for each group they put in the tree")]
    public long CreateLimitGroupCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to B1D2D0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Start of the hit SFX of ID 310163, whose number is limited; the oldest comes first</summary>
    [FieldOffset(0x188)]
    [Source("B1A710 keeps only SFX 310163 here, entries of 440, and drops the oldest when the vector is full; B19160 reserves GameSystemParam's largest SFX number")]
    public nint LimitedHitSfxBegin;

    /// <summary>End of the hit SFX whose number is limited</summary>
    [FieldOffset(0x190)]
    [Source("end of that vector")]
    public nint LimitedHitSfxEnd;

    /// <summary>End of the memory reserved for the limited hit SFX</summary>
    [FieldOffset(0x198)]
    [Source("capacity end of that vector")]
    public nint LimitedHitSfxCapacityEnd;

    /// <summary>Homing target changes from another player arrived this frame</summary>
    [FieldOffset(0x1A0)]
    [Source("B1D600 clears it, then sets it when packet 41 arrives; B20850 tests it")]
    public bool HasReceivedTargetChanges;

    /// <summary>Debug: draws the direction of every bullet</summary>
    [FieldOffset(0x1A1)]
    [Source("debug menu B1C560, item for drawing bullet directions; B1EDD0 then calls B101D0 for each bullet")]
    public bool DebugDrawDirections;

    /// <summary>Debug: part of its speed a sliding bullet keeps when it touches the floor; default 0.97</summary>
    [FieldOffset(0x1A4)]
    [Source("debug menu B1C560, item for the speed damping of sliding bullets on floor hits; constructor sets 0.97; B126E0 multiplies the speed with it")]
    public float SlideFloorDampRate;

    /// <summary>Debug: meant for how much of its previous direction a sliding bullet keeps. Not used in this game.</summary>
    [FieldOffset(0x1A8)]
    [Source("debug menu B1C560, item for the share of the previous move direction of sliding bullets; constructor B19290 sets 0; nothing else uses it")]
    public float SlidePreviousMoveRate;

    /// <summary>Debug: meant for an outside force on sliding bullets. Not used in this game.</summary>
    [FieldOffset(0x1AC)]
    [Source("debug menu B1C560, item for the outside force on sliding bullets; constructor B19290 sets 0; nothing else uses it")]
    public float SlideExternalForce;

    /// <summary>Frames since the peak counters were last reset (every 30 frames)</summary>
    [FieldOffset(0x1B0)]
    [Source("B1EEE0 sets it back at 30 together with the peaks")]
    public int DebugPeakFrameCount;

    /// <summary>Pool emitters in use</summary>
    [FieldOffset(0x1B4)]
    [Source("B1EEE0 counts the pool each frame")]
    public int DebugEmitterCount;

    /// <summary>Most emitters in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1B8)]
    [Source("B1EEE0 keeps the largest count")]
    public int DebugEmitterPeak;

    /// <summary>Pool bullets in use</summary>
    [FieldOffset(0x1BC)]
    [Source("B1EEE0 counts the pool each frame")]
    public int DebugBulletCount;

    /// <summary>Most bullets in use in the last 30 frames, with those beyond the pool</summary>
    [FieldOffset(0x1C0)]
    [Source("B1EEE0 keeps the largest count")]
    public int DebugBulletPeak;

    /// <summary>Debug: meant to draw the raycasts of prism stones and keep each for a minute. Not used in this game.</summary>
    [FieldOffset(0x1C4)]
    [Source("debug menu B1C560, item 七色石レイキャスト描画, whose text adds that it stays for 1 minute; nothing else uses it")]
    public bool DebugDrawPrismStoneRaycast;

    /// <summary>Debug: gives every bullet and emitter its own debug menu</summary>
    [FieldOffset(0x1C5)]
    [Source("debug menu B1C560, item for enabling the bullet instance menu; B10780 and B08F30 test it")]
    public bool DebugEnableBulletMenu;
}
