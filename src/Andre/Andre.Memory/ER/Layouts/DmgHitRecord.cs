using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::DmgHitRecordManImp points to at 0x18. It has no vtable, so the game doesn't tell its name. The targets one attack or bullet has hit so far</summary>
[GameClass("CS::DmgHitRecordManImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DmgHitRecord
{
    /// <summary>First target hit; 0 when nothing was hit</summary>
    [FieldOffset(0x0)]
    [Source("function 51CDB0 walks the hit targets and inserts new ones, sorted by handle")]
    public nint FirstHit;

    /// <summary>Seconds a target stays in the record before it can be hit again; 0 or less keeps targets as long as the record exists</summary>
    [FieldOffset(0x8)]
    [Source("51CDB0 copies it into each new hit, 51D6B0 counts that copy down and removes the hit; set from Bullet.dmgHitRecordLifeTime")]
    public float HitLifetime;

    /// <summary>Next record; 0 at the end</summary>
    [FieldOffset(0x10)]
    [Source("function 51E380 walks the timed records through it")]
    public DmgHitRecord* Next;

    /// <summary>Number of attacks or bullets sharing the record, in the low 30 bits; bit 30 marks a record in use, bit 31 one from the pool</summary>
    [FieldOffset(0x18)]
    [Source("bullets and attacks add one while they use the record; 51D6B0 sets and clears bit 30, 51DF70 sets bit 31")]
    public int UserCount;

    /// <summary>Memory source of Text</summary>
    [FieldOffset(0x20)]
    [Source("51CD00 frees the text with it")]
    public nint TextAllocator;

    /// <summary>Text that names the attack or bullet the record is for</summary>
    [FieldOffset(0x28)]
    [Source("inferred: 3960B0 and 5245E0 make texts such as normal and the attack's ID and hand them to the function that takes a record (51DF70); 51CD00 frees it when TextCapacity is 10h or more, otherwise the characters stand here")]
    public nint Text;

    /// <summary>Characters in Text</summary>
    [FieldOffset(0x38)]
    [Source("51CD00 sets it to 0 with the text")]
    public long TextLength;

    /// <summary>Characters Text has room for</summary>
    [FieldOffset(0x40)]
    [Source("51CD00 compares it with 10h and sets it back to 0Fh")]
    public long TextCapacity;
}
