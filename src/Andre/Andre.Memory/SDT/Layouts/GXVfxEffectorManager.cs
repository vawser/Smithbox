using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXVFX::GXVfxEffectorManager. Manages the effectors that push effects around, such as wind areas and moving collisions</summary>
[GameClass("GXVFX::GXVfxEffectorManager", Vtable = 0x326A1D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXVfxEffectorManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the manager</summary>
    [FieldOffset(0x10)]
    [Source("400DF0 stores its argument and allocates all tables from it")]
    public nint Allocator;

    /// <summary>Pool with the memory of the effectors</summary>
    [FieldOffset(0x18)]
    [Source("400DF0 makes it for parts of 50h bytes; effectors are taken from it (1A84D10) and given back (1A84D80)")]
    public BlockPool* EffectorPool;

    /// <summary>Table from slot to effector; -1 = free slot</summary>
    [FieldOffset(0x20)]
    [Source("401AC0 stores the new effector here at the slot its handle names; 8192 slots (400DF0)")]
    public nint EffectorSlots;

    /// <summary>Allocator of the list of effectors</summary>
    [FieldOffset(0x28)]
    [Source("401330 frees a list node with it")]
    public nint EffectorListAllocator;

    /// <summary>Head node of the list of effectors</summary>
    [FieldOffset(0x30)]
    [Source("4011F0 walks the list and updates each effector")]
    public nint EffectorListHead;

    /// <summary>Number of effectors</summary>
    [FieldOffset(0x38)]
    [Source("401AC0 raises it for each new effector")]
    public long EffectorCount;

    /// <summary>Handle of each used slot; -1 = free slot</summary>
    [FieldOffset(0x40)]
    [Source("401AC0 stores slot and serial number per slot; 4016E0 looks for -1")]
    public nint HandleTable;

    /// <summary>Transform a new effector starts with</summary>
    [FieldOffset(0x50)]
    [Source("401530 copies it into a new effector")]
    public Matrix4x4 DefaultTransform;

    /// <summary>Not named yet. Seen: passed as xmm0 to 19DE730; copied to another object; set to 0.</summary>
    [FieldOffset(0x90)]
    public uint Unk_90;

    /// <summary>Serial number for the next handle, so an old handle can't match a reused slot</summary>
    [FieldOffset(0xA4)]
    [Source("401AC0 puts it in the upper half of a handle, then raises it")]
    public uint NextHandleSerial;

    /// <summary>Slot where the last effector was added or removed</summary>
    [FieldOffset(0xA8)]
    [Source("401AC0 and 401330 set it to the slot just used or freed; 4016E0 starts its search there")]
    public int LastSlot;

    /// <summary>Number of slots for effectors</summary>
    [FieldOffset(0xAC)]
    [Source("400DF0 sets 8192; every lookup checks the slot against it")]
    public int SlotCapacity;

    /// <summary>Table from slot to client: an object that keeps its own list of effectors</summary>
    [FieldOffset(0xB0)]
    [Source("401BA0 stores a new client here at the slot its handle names; 405DE0 looks it up")]
    public nint ClientSlots;

    /// <summary>Allocator of the list of clients</summary>
    [FieldOffset(0xB8)]
    [Source("401BA0 allocates a list node with it")]
    public nint ClientListAllocator;

    /// <summary>Head node of the list of clients</summary>
    [FieldOffset(0xC0)]
    [Source("401330 walks the list and takes a removed effector out of each client")]
    public nint ClientListHead;

    /// <summary>Number of clients</summary>
    [FieldOffset(0xC8)]
    [Source("401BA0 raises it for each new client")]
    public long ClientCount;

    /// <summary>Handle of each used client slot; -1 = free slot</summary>
    [FieldOffset(0xD0)]
    [Source("401BA0 stores slot and serial number per slot; 401760 looks for -1")]
    public nint ClientHandleTable;

    /// <summary>Serial number for the next client handle</summary>
    [FieldOffset(0xDC)]
    [Source("401BA0 puts it in the upper half of a handle, then raises it")]
    public uint NextClientSerial;

    /// <summary>Slot that was last used for a client</summary>
    [FieldOffset(0xE0)]
    [Source("401760 starts its search for a free slot here")]
    public int LastClientSlot;

    /// <summary>Number of slots for clients</summary>
    [FieldOffset(0xE4)]
    [Source("400DF0 sets 256; 401760 and 405DE0 check slots against it")]
    public int ClientSlotCapacity;

    [FieldOffset(0xE8)]
    [Source("constructor 19FBEA0 called on it in 400BA0; taken around every change")]
    public DLPlainLightMutex Lock;

    /// <summary>Whether the manager is ready</summary>
    [FieldOffset(0x118)]
    [Source("400DF0 sets it at its end; 401AC0, 4016E0 and 405DE0 do nothing without it")]
    public bool IsInitialized;

    /// <summary>Allocator of the list of effectors waiting to be removed</summary>
    [FieldOffset(0x120)]
    [Source("401170 passes it as the head of the vector at +128")]
    public nint PendingRemovalsAllocator;

    /// <summary>Handles of the effectors to be removed</summary>
    [FieldOffset(0x128)]
    [Source("401170 adds the handle an effect area gives up; 4012B0 removes each of them and empties the list")]
    public nint PendingRemovalsBegin;

    [FieldOffset(0x130)]
    [Source("end of the vector at +128 (4012B0)")]
    public nint PendingRemovalsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x138)]
    [Source("400DF0 compares it with the start to make room for 64")]
    public nint PendingRemovalsCapacityEnd;
}
