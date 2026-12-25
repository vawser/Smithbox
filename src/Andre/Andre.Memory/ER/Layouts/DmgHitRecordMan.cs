using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DmgHitRecordManImp. Remembers which targets an attack has hit already, so one swing or bullet hits each only once</summary>
[GameClass("CS::DmgHitRecordManImp", Vtable = 0x2A51DD0, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First unused hit record</summary>
    [FieldOffset(0x8)]
    [Source("function 51DF70 takes a record from here")]
    public DmgHitRecord* FirstFreeRecord;

    /// <summary>Memory of the hit record pool</summary>
    [FieldOffset(0x10)]
    [Source("constructor 51DA80 allocates it and links it into FirstFreeRecord")]
    public nint RecordPool;

    /// <summary>First hit record that is kept for a limited time</summary>
    [FieldOffset(0x18)]
    [Source("function 51E380 counts the lifetimes of this list down")]
    public DmgHitRecord* FirstTimedRecord;

    /// <summary>First unused hit target entry</summary>
    [FieldOffset(0x20)]
    [Source("function 51E050 takes an entry for each new hit target, 51E290 gives it back")]
    public nint FirstFreeHit;

    /// <summary>Memory of the hit target entry pool</summary>
    [FieldOffset(0x28)]
    [Source("constructor 51DA80 allocates it and links it into FirstFreeHit")]
    public nint HitPool;

    /// <summary>First unused priority record</summary>
    [FieldOffset(0x30)]
    [Source("function 51DEB0 takes one, called by the priorityRecord code 4A4E30")]
    public nint FirstFreePriorityRecord;

    /// <summary>Memory of the priority record pool</summary>
    [FieldOffset(0x38)]
    [Source("constructor 51DA80 allocates it and links it into FirstFreePriorityRecord")]
    public nint PriorityRecordPool;

    /// <summary>vtable of an embedded DLKR::DLPlainAdaptiveMutex&lt;-1&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x40)]
    public nint DLPlainAdaptiveMutex_1;

    /// <summary>Hit records in use from the pool</summary>
    [FieldOffset(0x78)]
    [Source("function 51DF70 counts records taken from the pool")]
    public int PooledRecordCount;

    /// <summary>Hit records in use beyond the pool</summary>
    [FieldOffset(0x7C)]
    [Source("function 51DF70 counts records allocated once the pool is empty")]
    public int HeapRecordCount;

    /// <summary>Hit target entries in use from the pool</summary>
    [FieldOffset(0x80)]
    [Source("function 51E050 counts entries taken from the pool")]
    public int PooledHitCount;

    /// <summary>Hit target entries in use beyond the pool</summary>
    [FieldOffset(0x84)]
    [Source("function 51E050 counts entries allocated once the pool is empty")]
    public int HeapHitCount;

    /// <summary>Priority records in use from the pool</summary>
    [FieldOffset(0x88)]
    [Source("function 51DEB0 counts records taken from the pool")]
    public int PooledPriorityRecordCount;

    /// <summary>Priority records in use beyond the pool</summary>
    [FieldOffset(0x8C)]
    [Source("function 51DEB0 counts records allocated once the pool is empty")]
    public int HeapPriorityRecordCount;

    /// <summary>Not named yet. Seen: passed as rdx to 522A10; tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: passed as rdx to 549A570; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: passed as rdx to 59F98E5; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
