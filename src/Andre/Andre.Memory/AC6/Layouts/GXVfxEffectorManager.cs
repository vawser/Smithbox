using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXVFX::I::GXVfxEffectorManager. Manages the effectors that push effects around, such as moving collisions</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager", Vtable = 0x3FBBBC8, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct GXVfxEffectorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x10)]
    [Source("26AE880 allocates each effector with it")]
    public nint Allocator;

    /// <summary>Pool with the memory of the effectors</summary>
    [FieldOffset(0x18)]
    [Source("26AE880 takes the memory of a new effector from it with 29AE090")]
    public BlockPool* EffectorPool;

    /// <summary>Table from slot to effector; -1 = free slot</summary>
    [FieldOffset(0x20)]
    [Source("pointer per slot, looked up from a handle in 26ACCE0")]
    public nint EffectorSlots;

    /// <summary>Start of the list of effectors</summary>
    [FieldOffset(0x28)]
    [Source("std::list, node freed with it")]
    public nint EffectorListAllocator;

    /// <summary>Head node of the list of effectors</summary>
    [FieldOffset(0x30)]
    [Source("list walked in 26ADA40 and 26AEA90")]
    public nint EffectorListHead;

    /// <summary>Number of effectors</summary>
    [FieldOffset(0x38)]
    [Source("list count, raised in 26AEE40")]
    public long EffectorCount;

    /// <summary>Handle of each used slot; -1 = free slot</summary>
    [FieldOffset(0x40)]
    [Source("slot and serial number stored per slot in 26AEE40")]
    public nint HandleTable;

    /// <summary>Transform a new effector starts with</summary>
    [FieldOffset(0x50)]
    [Source("26AE880 copies it into a new effector")]
    public Matrix4x4 DefaultTransform;

    /// <summary>Not named yet. Seen: passed as xmm0 to 2923280; copied to another object; set to 0.</summary>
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
    [Source("26AEF20 stores the new object here at the slot its handle names, the same scheme as +20")]
    public nint ClientSlots;

    /// <summary>Start of the list of clients</summary>
    [FieldOffset(0xB8)]
    [Source("std::list, node freed with it")]
    public nint ClientListAllocator;

    /// <summary>Head node of the list of clients</summary>
    [FieldOffset(0xC0)]
    [Source("list walked in 26AE680, which removes an effector from each")]
    public nint ClientListHead;

    /// <summary>Number of clients</summary>
    [FieldOffset(0xC8)]
    [Source("list count, raised in 26AEF20")]
    public long ClientCount;

    /// <summary>Handle of each used slot of the second table; -1 = free slot</summary>
    [FieldOffset(0xD0)]
    [Source("same scheme as +40, searched for a free slot in 26AEDC0")]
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
    [Source("limit in the free slot search 26AEDC0")]
    public int ClientSlotCapacity;

    [FieldOffset(0xE8)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Whether the manager is ready</summary>
    [FieldOffset(0x118)]
    [Source("26AD660 sets it at its end; constructor 26ABD30 and 26AC0E0 clear it; 26ACC00 and 26ACCE0 do nothing without it")]
    public bool IsInitialized;

    /// <summary>Allocator of the list of effectors that end by themselves</summary>
    [FieldOffset(0x120)]
    [Source("26AF500 passes it as the head of the vector at +128")]
    public nint TimedEffectorsAllocator;

    /// <summary>Start of the list of effectors that end by themselves</summary>
    [FieldOffset(0x128)]
    [Source("26AD830 walks entries of 18h bytes: handle, lifetime, time passed; one over its lifetime goes to the removals")]
    public nint TimedEffectorsBegin;

    /// <summary>End of the list of effectors that end by themselves</summary>
    [FieldOffset(0x130)]
    [Source("end of the vector at +128 (26AD830)")]
    public nint TimedEffectorsEnd;

    /// <summary>End of the memory of the list of effectors that end by themselves</summary>
    [FieldOffset(0x138)]
    [Source("26AF500 compares the end with it before it enlarges the list")]
    public nint TimedEffectorsCapacityEnd;

    /// <summary>Allocator of the list of effectors waiting to be removed</summary>
    [FieldOffset(0x140)]
    [Source("26AD830 adds the handles of ended effectors to the list with it")]
    public nint PendingRemovalsAllocator;

    /// <summary>Start of the effector slots to be removed</summary>
    [FieldOffset(0x148)]
    [Source("vector walked in 26AD830, which removes each slot and empties it")]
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
