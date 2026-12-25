using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::DmgHitRecordManImp points to at 0x18. It has no vtable, so the game doesn't tell its name. The targets one attack or bullet has hit so far</summary>
[GameClass("CS::DmgHitRecordManImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DmgHitRecord
{
    /// <summary>First target hit; 0 when nothing was hit</summary>
    [FieldOffset(0x0)]
    [Source("function 52DE70 walks the hit targets and inserts new ones, sorted by handle")]
    public nint FirstHit;

    /// <summary>Seconds a target stays in the record before it can be hit again; 0 or less keeps targets as long as the record exists</summary>
    [FieldOffset(0x8)]
    [Source("52DE70 copies it into each new hit, 52E7F0 counts that copy down and removes the hit; set from Bullet.dmgHitRecordLifeTime")]
    public float HitLifetime;

    /// <summary>Next record; 0 at the end</summary>
    [FieldOffset(0x10)]
    [Source("function 52F3B0 walks the timed records through it")]
    public DmgHitRecord* Next;

    /// <summary>Number of attacks or bullets sharing the record, in the low 30 bits; bit 30 is on while its hits run out of time one by one, bit 31 marks a record of the pool</summary>
    [FieldOffset(0x18)]
    [Source("bullets and attacks add one while they use the record; 52E7F0 sets bit 30 while it counts the hits of the record down, constructor 52DC70 sets bit 31 for the records of the pool")]
    public int UserCount;

    /// <summary>Memory source of Text</summary>
    [FieldOffset(0x20)]
    [Source("52E8C0 frees the text with it")]
    public nint TextAllocator;

    /// <summary>Text that names the attack or bullet the record is for</summary>
    [FieldOffset(0x28)]
    [Source("inferred: 34A890, 5361F0 and 343080 make texts such as normal or share and an ID and hand them to the function that takes a record (52EFD0); 52E8C0 frees it when TextCapacity is 10h or more, otherwise the characters stand here")]
    public nint Text;

    /// <summary>Characters in Text</summary>
    [FieldOffset(0x38)]
    [Source("52E8C0 sets it to 0 with the text")]
    public long TextLength;

    /// <summary>Characters Text has room for</summary>
    [FieldOffset(0x40)]
    [Source("52E8C0 compares it with 10h and sets it back to 0Fh")]
    public long TextCapacity;
}
