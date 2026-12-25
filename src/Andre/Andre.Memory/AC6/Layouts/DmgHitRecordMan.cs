using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::DmgHitRecordManImp. Remembers which targets an attack has hit already, so one swing or bullet hits each only as often as it may</summary>
[GameClass("CS::DmgHitRecordManImp", Vtable = 0x3840D88, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First unused hit record</summary>
    [FieldOffset(0x8)]
    [Source("function 996A20 takes a record from here")]
    public DmgHitRecord* FirstFreeRecord;

    /// <summary>Memory of the hit record pool, 96 records</summary>
    [FieldOffset(0x10)]
    [Source("constructor 996680 allocates it and links it into FirstFreeRecord")]
    public nint RecordPool;

    /// <summary>First hit record that is kept for a limited time</summary>
    [FieldOffset(0x18)]
    [Source("function 996EE0 counts the lifetimes of this list down")]
    public DmgHitRecord* FirstTimedRecord;

    /// <summary>First unused hit target entry</summary>
    [FieldOffset(0x20)]
    [Source("996B90 takes a hit from here, 996D10 puts it back")]
    public nint FirstFreeHit;

    /// <summary>Memory of the hit target entry pool, 96 entries</summary>
    [FieldOffset(0x28)]
    [Source("constructor 996680 allocates it and links it into FirstFreeHit")]
    public nint HitPool;

    /// <summary>First unused hit counter</summary>
    [FieldOffset(0x30)]
    [Source("996AE0 takes a hit counter from here, 996CF0 puts it back")]
    public nint FirstFreeHitCount;

    /// <summary>Memory of the hit counter pool, 96 counters</summary>
    [FieldOffset(0x38)]
    [Source("constructor 996680 allocates it and links it into FirstFreeHitCount")]
    public nint HitCountPool;

    /// <summary>Hit records in use from the pool</summary>
    [FieldOffset(0x40)]
    [Source("996A20 counts records taken from the pool")]
    public int PooledRecordCount;

    /// <summary>Hit records in use beyond the pool</summary>
    [FieldOffset(0x44)]
    [Source("996A20 counts records allocated once the pool is empty, 9960E0 takes them off")]
    public int HeapRecordCount;

    /// <summary>Hit target entries in use from the pool</summary>
    [FieldOffset(0x48)]
    [Source("996B90 counts hits taken from the pool, 996D10 takes them off")]
    public int PooledHitCount;

    /// <summary>Hit target entries in use beyond the pool</summary>
    [FieldOffset(0x4C)]
    [Source("996B90 counts hits allocated once the pool is empty")]
    public int HeapHitCount;

    /// <summary>Hit counters in use from the pool</summary>
    [FieldOffset(0x50)]
    [Source("996AE0 counts hit counters taken from the pool, 996CF0 takes them off")]
    public int PooledHitCounterCount;

    /// <summary>Hit counters in use beyond the pool</summary>
    [FieldOffset(0x54)]
    [Source("996AE0 counts hit counters allocated once the pool is empty, 996410 takes them off")]
    public int HeapHitCounterCount;
}
