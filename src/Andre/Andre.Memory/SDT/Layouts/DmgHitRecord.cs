using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::DmgHitRecordManImp points to at 0x18. It has no vtable, so the game doesn't tell its name. The targets one attack or bullet has hit so far</summary>
[GameClass("NS_SPRJ::DmgHitRecordManImp+18", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DmgHitRecord
{
    /// <summary>First target hit; 0 when nothing was hit</summary>
    [FieldOffset(0x0)]
    [Source("9957F0 walks the hit targets and inserts new ones, sorted by handle")]
    public nint FirstHit;

    /// <summary>Seconds a target stays in the record before it can be hit again; 0 or less keeps targets as long as the record exists</summary>
    [FieldOffset(0x8)]
    [Source("995E70 stores it; 9957F0 copies it into each new hit, 9959E0 counts that copy down and removes the hit")]
    public float HitLifetime;

    /// <summary>Next record; 0 at the end</summary>
    [FieldOffset(0x10)]
    [Source("996020 walks the records through it")]
    public DmgHitRecord* Next;

    /// <summary>Users of the record in the low 30 bits: attacks, bullets and the list of timed records; bit 31 marks a record from the pool</summary>
    [FieldOffset(0x18)]
    [Source("9987D0 adds one for a shared record, 99B0B0 takes one off; 995AA0 leaves bit 31 on a pool record, 9959E0 sets and clears bit 30 while it walks the timed list")]
    public int UserCount;
}
