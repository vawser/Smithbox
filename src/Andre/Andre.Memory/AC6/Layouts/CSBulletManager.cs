using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBulletManagerImp. Its size isn't known: the struct ends at the last field found. Holds every live bullet, bullet emitter and bullet field, their pools, and the network messages about them</summary>
[GameClass("CS::CSBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2C8)]
public unsafe struct CSBulletManager
{
    /// <summary>Pool of 1024 bullets</summary>
    [FieldOffset(0x0)]
    [Source("constructor 6A4EB0 allocates 1024 bullets of 1920h bytes; 6AA740 finds a bullet by the low 14 bits of its handle")]
    public CSBulletIns* BulletPool;

    /// <summary>First live bullet</summary>
    [FieldOffset(0x8)]
    [Source("6AA740 and 6A7AA0 walk it")]
    public CSBulletIns* FirstBullet;

    /// <summary>First unused bullet of the pool</summary>
    [FieldOffset(0x10)]
    [Source("6AB7F0 takes the next bullet here")]
    public CSBulletIns* FirstFreeBullet;

    /// <summary>Live bullets allocated beyond the pool, at most 1024</summary>
    [FieldOffset(0x18)]
    [Source("6AB7F0 counts up when the pool is empty and stops at 400h, 6A7AA0 counts down")]
    public int ExtraBulletCount;

    /// <summary>Running number that gives each extra bullet its handle</summary>
    [FieldOffset(0x1C)]
    [Source("6AB7F0 only ever counts up, used in the handle")]
    public int ExtraBulletCounter;

    /// <summary>Pool of 1024 bullet emitters</summary>
    [FieldOffset(0x20)]
    [Source("constructor 6A4EB0 allocates 1024 objects of BA0h bytes; 6AA490 finds one by handle")]
    public nint EmitterPool;

    /// <summary>First live bullet emitter</summary>
    [FieldOffset(0x28)]
    [Source("6AA490 goes through it for emitters outside the pool")]
    public nint FirstEmitter;

    /// <summary>First unused bullet emitter of the pool</summary>
    [FieldOffset(0x30)]
    [Source("constructor 6A4EB0 links the whole EmitterPool here")]
    public nint FirstFreeEmitter;

    /// <summary>Pool of 4 hit SFX sets</summary>
    [FieldOffset(0x40)]
    [Source("constructor 6A4EB0 builds 4 sets of 2F20h bytes with 680300")]
    public BulletHitSfxSet* HitSfxSetPool;

    /// <summary>First per-owner hit SFX set in use</summary>
    [FieldOffset(0x48)]
    [Source("6ADB80 walks it and frees the sets of owners that are gone")]
    public BulletHitSfxSet* FirstHitSfxSet;

    /// <summary>First unused hit SFX set</summary>
    [FieldOffset(0x50)]
    [Source("6A7B50 takes a set here, 6ADB80 gives it back")]
    public BulletHitSfxSet* FirstFreeHitSfxSet;

    /// <summary>Hit SFX sets allocated beyond the pool, at most 28</summary>
    [FieldOffset(0x58)]
    [Source("6A7B50 counts sets allocated when the pool is empty, at most 1C hex")]
    public int ExtraHitSfxSetCount;

    /// <summary>Running number that gives each extra hit SFX set its own handle</summary>
    [FieldOffset(0x5C)]
    [Source("6A7B50 only ever counts up when the pool of sets is empty")]
    public int ExtraHitSfxSetCounter;

    /// <summary>Turns off the fields that Bullet.attachEffectType2 creates</summary>
    [FieldOffset(0xB8)]
    [Source("6A8920 and 6A6F80 skip the fields when set")]
    public bool DisableBulletFields;

    /// <summary>The lists are being walked through right now</summary>
    [FieldOffset(0xBC)]
    [Source("6ACF20, 6ADA30 and 6ACDC0 set it around the walk through the emitters and bullets")]
    public bool IsUpdatingLists;

    /// <summary>First bullet field in use</summary>
    [FieldOffset(0xC0)]
    [Source("6AD1A0 walks it, 6A6F80 fills it")]
    public BulletField* FirstBulletField;

    /// <summary>Messages about new bullets for the other players</summary>
    [FieldOffset(0x138)]
    [Source("6A84C0 adds the message about a bullet that was fired")]
    public nint NewBulletMessages;

    /// <summary>Messages about bullet hits for the other players</summary>
    [FieldOffset(0x1B0)]
    [Source("constructor 6A4EB0: list of CS::BULLET_ON_HIT_SYNC_INFO at +1A8")]
    public nint HitMessages;

    /// <summary>Guards the bullet lists</summary>
    [FieldOffset(0x270)]
    [Source("6AA740 holds it while it looks a bullet up")]
    public nint Lock;

    /// <summary>Guards the SFX of the bullets</summary>
    [FieldOffset(0x290)]
    [Source("698AD0 holds it while it lets go of a bullet's SFX")]
    public nint SfxLock;

    /// <summary>Guards NewBulletMessages</summary>
    [FieldOffset(0x2C0)]
    [Source("6A84C0 holds it while it adds a message")]
    public nint MessageLock;
}
