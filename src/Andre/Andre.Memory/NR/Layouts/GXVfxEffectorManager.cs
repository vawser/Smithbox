using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXVFX::I::GXVfxEffectorManager. Its size isn't known: the struct ends at the last field found. Manages the effectors that push effects around, such as moving collisions</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct GXVfxEffectorManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of GXVFX::I::GXVfxEffectorManager.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x10)]
    [Source("1E99CA0 allocates all tables from it")]
    public nint Allocator;

    /// <summary>Pool with the memory of the effectors</summary>
    [FieldOffset(0x18)]
    [Source("1E99CA0 creates it; 1E98870 takes effectors from it and 1E9AC60 returns them")]
    public BlockPool* EffectorPool;

    /// <summary>Table from slot to effector; -1 = free slot</summary>
    [FieldOffset(0x20)]
    [Source("pointer per slot, looked up from a handle in 1E99370")]
    public nint EffectorSlots;

    /// <summary>Start of the list of effectors</summary>
    [FieldOffset(0x28)]
    [Source("list nodes are freed with it in 1E9AE10")]
    public nint EffectorListAllocator;

    /// <summary>Head node of the list of effectors</summary>
    [FieldOffset(0x30)]
    [Source("list walked in 1E9AE10")]
    public nint EffectorListHead;

    /// <summary>Number of effectors</summary>
    [FieldOffset(0x38)]
    [Source("list count, raised in 1E9B140")]
    public long EffectorCount;

    /// <summary>Handle of each used slot; -1 = free slot</summary>
    [FieldOffset(0x40)]
    [Source("slot and serial number stored per slot in 1E9B140")]
    public nint HandleTable;

    /// <summary>Transform a new effector starts with</summary>
    [FieldOffset(0x50)]
    [Source("1E98870 and 1E98CF0 pass it to each new effector")]
    public Matrix4x4 DefaultTransform;

    /// <summary>Not named yet. Seen: passed as xmm0 to 214E8D0; copied to another object.</summary>
    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    /// <summary>Serial number for the next handle, so an old handle can't match a reused slot</summary>
    [FieldOffset(0xA4)]
    [Source("1E9B140 puts it in the upper half of a handle, then raises it")]
    public uint NextHandleSerial;

    /// <summary>Slot where the last effector was added or removed</summary>
    [FieldOffset(0xA8)]
    [Source("set to the slot that was just used (1E98870) or freed (1E9AC60)")]
    public int LastSlot;

    /// <summary>Number of slots for effectors</summary>
    [FieldOffset(0xAC)]
    [Source("limit for slot numbers")]
    public int SlotCapacity;

    /// <summary>Table from slot to client: an object that keeps its own data for each effector</summary>
    [FieldOffset(0xB0)]
    [Source("1E98C9F stores the new object here at the slot its handle names")]
    public nint ClientSlots;

    /// <summary>Start of the list of clients</summary>
    [FieldOffset(0xB8)]
    [Source("list nodes are freed with it in 1E9AE10")]
    public nint ClientListAllocator;

    /// <summary>Head node of the list of clients</summary>
    [FieldOffset(0xC0)]
    [Source("list walked in 1E9AC60, which removes an effector from each")]
    public nint ClientListHead;

    /// <summary>Number of clients</summary>
    [FieldOffset(0xC8)]
    [Source("list count, raised in 1E98B20")]
    public long ClientCount;

    /// <summary>Handle of each used slot of the second table; -1 = free slot</summary>
    [FieldOffset(0xD0)]
    [Source("1E98B20 searches it for a free slot")]
    public nint ClientHandleTable;

    /// <summary>Serial number for the next handle of the second table</summary>
    [FieldOffset(0xDC)]
    [Source("1E98B20 puts it in the upper half of a handle, then raises it")]
    public uint NextClientSerial;

    /// <summary>Slot that was last used in the second table</summary>
    [FieldOffset(0xE0)]
    [Source("1E98B20 starts its search for a free slot here")]
    public int LastClientSlot;

    /// <summary>Number of slots in the second table</summary>
    [FieldOffset(0xE4)]
    [Source("limit of the search in 1E98B20")]
    public int ClientSlotCapacity;

    /// <summary>Whether the manager is ready</summary>
    [FieldOffset(0x118)]
    [Source("set at the end of 1E99CA0, cleared by 1E9AE10, checked before every use")]
    public bool IsInitialized;

    /// <summary>Start of the list of effectors that end by themselves</summary>
    [FieldOffset(0x128)]
    [Source("1E99E70 walks entries of 18h bytes: handle, lifetime, time passed; one over its lifetime goes to the removals")]
    public nint TimedEffectorsBegin;

    /// <summary>End of the list of effectors that end by themselves</summary>
    [FieldOffset(0x130)]
    [Source("end of the vector at +128 (1E99E70)")]
    public nint TimedEffectorsEnd;

    /// <summary>Allocator of the list of effectors waiting to be removed</summary>
    [FieldOffset(0x140)]
    [Source("1E99E70 passes it as the head of the vector at +148 when it adds an effector (724F00)")]
    public nint PendingRemovalsAllocator;

    /// <summary>Start of the effector handles to be removed</summary>
    [FieldOffset(0x148)]
    [Source("vector walked in 1E99E70, which removes each effector and empties it")]
    public nint PendingRemovalsBegin;

    /// <summary>End of the effector handles to be removed</summary>
    [FieldOffset(0x150)]
    [Source("end of the vector; 1E99EDE adds an entry here and 1E9A009 sets it back to the start")]
    public nint PendingRemovalsEnd;

    /// <summary>End of the memory for the removals</summary>
    [FieldOffset(0x158)]
    [Source("1E99ED2 compares the end with it before it enlarges the vector")]
    public nint PendingRemovalsCapacityEnd;
}
