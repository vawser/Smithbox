using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::DmgHitRecordManImp points to at 0x18. It has no vtable, so the game doesn't tell its name. The targets one attack or bullet has hit so far</summary>
[GameClass("CS::DmgHitRecordManImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D)]
public unsafe struct DmgHitRecord
{
    /// <summary>First target hit; 0 when nothing was hit</summary>
    [FieldOffset(0x0)]
    [Source("995AC0 searches the hits from here and appends new ones")]
    public nint FirstHit;

    /// <summary>First of the counters of how often each target was hit</summary>
    [FieldOffset(0x8)]
    [Source("995F80 finds or makes the counter of a target here")]
    public nint FirstHitCount;

    /// <summary>Seconds until a character can be hit again; 0 or less keeps it for as long as the record exists</summary>
    [FieldOffset(0x10)]
    [Source("687990 copies Bullet.hitInterval; 995AC0 gives it to new hits on characters")]
    public float HitLifetime;

    /// <summary>Seconds until an asset or the map can be hit again</summary>
    [FieldOffset(0x14)]
    [Source("687990 copies Bullet.hitIntervalAsset; 995AC0 gives it to new hits on anything but characters")]
    public float AssetHitLifetime;

    /// <summary>How often one character can be hit, 0 for no limit</summary>
    [FieldOffset(0x18)]
    [Source("687990 copies Bullet.hitCount; 995AC0 keeps the target for good once its counter reaches it")]
    public int MaxHits;

    /// <summary>How often one asset can be hit, 0 for no limit</summary>
    [FieldOffset(0x1C)]
    [Source("687990 copies Bullet.hitCountAsset; 995AC0 uses it for anything but characters")]
    public int MaxAssetHits;

    /// <summary>Next record; 0 at the end</summary>
    [FieldOffset(0x20)]
    [Source("996EE0 walks the timed records through it")]
    public DmgHitRecord* Next;

    /// <summary>Number of users that keep the record alive</summary>
    [FieldOffset(0x28)]
    [Source("9960E0 sets it to 1, 996EE0 frees the record at the last user")]
    public int UserCount;

    /// <summary>
    /// Bit 0: IsTimed. The record is on the manager's list of timed records (995EA0 sets it while a lifetime is above 0 and the record is in use)<br/>
    /// Bit 1: IsPooled. The record comes from the pool (9960E0 gives the record back to the pool when it is set, else to the heap)<br/>
    /// </summary>
    [FieldOffset(0x2C)]
    public byte Flags_2C;
    public readonly bool IsTimed => (Flags_2C >> 0 & 1) != 0;
    public readonly bool IsPooled => (Flags_2C >> 1 & 1) != 0;
}
