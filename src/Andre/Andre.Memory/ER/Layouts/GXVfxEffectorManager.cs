using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXVFX::I::GXVfxEffectorManager. Manages the effectors that push effects around, such as moving collisions</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager", Vtable = 0x3062498, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct GXVfxEffectorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x10)]
    [Source("all tables are allocated from it in 1CB0CD0")]
    public nint Allocator;

    /// <summary>Pool with the memory of the effectors</summary>
    [FieldOffset(0x18)]
    [Source("effectors are taken from and returned to it (1F37F80, 1F37FF0)")]
    public BlockPool* EffectorPool;

    /// <summary>Table from slot to effector; -1 = free slot</summary>
    [FieldOffset(0x20)]
    [Source("pointer per slot, looked up from a handle in 1CB0350")]
    public nint EffectorSlots;

    /// <summary>Start of the list of effectors</summary>
    [FieldOffset(0x28)]
    [Source("std::list, node freed with it")]
    public nint EffectorListAllocator;

    /// <summary>Head node of the list of effectors</summary>
    [FieldOffset(0x30)]
    [Source("list walked in 1CB1320 and 1CB2330")]
    public nint EffectorListHead;

    /// <summary>Number of effectors</summary>
    [FieldOffset(0x38)]
    [Source("list count, raised in 1CB26A0")]
    public long EffectorCount;

    /// <summary>Handle of each used slot; -1 = free slot</summary>
    [FieldOffset(0x40)]
    [Source("slot and serial number stored per slot in 1CB26A0")]
    public nint HandleTable;

    /// <summary>Transform a new effector starts with</summary>
    [FieldOffset(0x50)]
    [Source("1CB2120 copies it into a new effector")]
    public Matrix4x4 DefaultTransform;

    /// <summary>Not named yet. Seen: passed as xmm0 to 1EBD430; copied to another object; set to 0.</summary>
    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    /// <summary>Serial number for the next handle, so an old handle can't match a reused slot</summary>
    [FieldOffset(0xA4)]
    [Source("goes in the upper half of a handle, then raised")]
    public uint NextHandleSerial;

    /// <summary>Slot where the last effector was added or removed</summary>
    [FieldOffset(0xA8)]
    [Source("set to the slot that was just used or freed")]
    public int LastSlot;

    /// <summary>Number of slots for effectors</summary>
    [FieldOffset(0xAC)]
    [Source("limit for slot numbers")]
    public int SlotCapacity;

    /// <summary>Table from slot to client: an object that keeps its own data for each effector</summary>
    [FieldOffset(0xB0)]
    [Source("1CB2780 stores the new object here at the slot its handle names, the same scheme as +20")]
    public nint ClientSlots;

    /// <summary>Start of the list of clients</summary>
    [FieldOffset(0xB8)]
    [Source("std::list, node freed with it")]
    public nint ClientListAllocator;

    /// <summary>Head node of the list of clients</summary>
    [FieldOffset(0xC0)]
    [Source("list walked in 1CB1E40, which removes an effector from each")]
    public nint ClientListHead;

    /// <summary>Number of clients</summary>
    [FieldOffset(0xC8)]
    [Source("list count, raised in 1CB2780")]
    public long ClientCount;

    /// <summary>Handle of each used slot of the second table; -1 = free slot</summary>
    [FieldOffset(0xD0)]
    [Source("same scheme as +40, searched for a free slot in 1CB2620")]
    public nint ClientHandleTable;

    /// <summary>Serial number for the next handle of the second table</summary>
    [FieldOffset(0xDC)]
    [Source("goes in the upper half of a handle, then raised")]
    public uint NextClientSerial;

    /// <summary>Slot that was last used in the second table</summary>
    [FieldOffset(0xE0)]
    [Source("search for a free slot starts here")]
    public int LastClientSlot;

    /// <summary>Number of slots in the second table</summary>
    [FieldOffset(0xE4)]
    [Source("limit in the free slot search 1CB2620")]
    public int ClientSlotCapacity;

    [FieldOffset(0xE8)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Whether the manager is ready</summary>
    [FieldOffset(0x118)]
    [Source("set at the end of 1CB0CD0, checked before every use")]
    public bool IsInitialized;

    /// <summary>Allocator of the list of effectors that end by themselves</summary>
    [FieldOffset(0x120)]
    [Source("1CB2D60 passes it as the head of the vector at +128")]
    public nint TimedEffectorsAllocator;

    /// <summary>Start of the list of effectors that end by themselves</summary>
    [FieldOffset(0x128)]
    [Source("1CB1110 walks entries of 18h bytes: handle, lifetime, time passed; one over its lifetime goes to the removals")]
    public nint TimedEffectorsBegin;

    /// <summary>End of the list of effectors that end by themselves</summary>
    [FieldOffset(0x130)]
    [Source("end of the vector at +128 (1CB1110)")]
    public nint TimedEffectorsEnd;

    /// <summary>End of the memory of the list of effectors that end by themselves</summary>
    [FieldOffset(0x138)]
    [Source("1CB2D60 compares the end with it before it enlarges the list")]
    public nint TimedEffectorsCapacityEnd;

    /// <summary>Allocator of the list of effectors waiting to be removed</summary>
    [FieldOffset(0x140)]
    [Source("1CAF7B0 passes it as the head of the vector at +148")]
    public nint PendingRemovalsAllocator;

    /// <summary>Start of the effector slots to be removed</summary>
    [FieldOffset(0x148)]
    [Source("vector walked in 1CB1110, which removes each slot and empties it")]
    public nint PendingRemovalsBegin;

    /// <summary>End of the effector slots to be removed</summary>
    [FieldOffset(0x150)]
    [Source("end of that vector")]
    public nint PendingRemovalsEnd;

    /// <summary>End of the memory for the removals</summary>
    [FieldOffset(0x158)]
    [Source("capacity end of that vector")]
    public nint PendingRemovalsCapacityEnd;
}
