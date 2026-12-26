using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DmgHitRecordManImp. Remembers which targets an attack has hit already, so one swing or bullet hits each only once</summary>
[GameClass("NS_SPRJ::DmgHitRecordManImp", Vtable = 0x2A16C38, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First unused hit record</summary>
    [FieldOffset(0x8)]
    [Source("995E70 takes a record from here")]
    public DmgHitRecord* FirstFreeRecord;

    /// <summary>Memory of the hit record pool, 96 records</summary>
    [FieldOffset(0x10)]
    [Source("constructor 995C50 allocates it and links it into FirstFreeRecord")]
    public nint RecordPool;

    /// <summary>First hit record whose targets can be hit again after a time</summary>
    [FieldOffset(0x18)]
    [Source("995E70 puts a new record with a HitLifetime above 0 in front, 996020 counts the lifetimes of this list down")]
    public DmgHitRecord* FirstTimedRecord;

    /// <summary>First unused hit target entry</summary>
    [FieldOffset(0x20)]
    [Source("995F30 takes an entry for each new hit target, 995FF0 gives it back")]
    public nint FirstFreeHit;

    /// <summary>Memory of the hit target entry pool, 96 entries</summary>
    [FieldOffset(0x28)]
    [Source("constructor 995C50 allocates it and links it into FirstFreeHit")]
    public nint HitPool;

    /// <summary>Hit records in use from the pool</summary>
    [FieldOffset(0x30)]
    [Source("995E70 counts records taken from the pool; debug text of 9A10A0")]
    public int PooledRecordCount;

    /// <summary>Hit records in use beyond the pool</summary>
    [FieldOffset(0x34)]
    [Source("995E70 counts records allocated once the pool is empty, 995AA0 takes one off")]
    public int HeapRecordCount;

    /// <summary>Hit target entries in use from the pool</summary>
    [FieldOffset(0x38)]
    [Source("995F30 counts entries taken from the pool, 995FF0 takes one off")]
    public int PooledHitCount;

    /// <summary>Hit target entries in use beyond the pool</summary>
    [FieldOffset(0x3C)]
    [Source("995F30 counts entries allocated once the pool is empty, 995BE0 takes one off")]
    public int HeapHitCount;
}
