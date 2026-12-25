using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLCR2D::LoadManagerImpl. Loader of the game's files: spreads the load requests over its devices</summary>
[GameClass("DLCR2D::LoadManagerImpl", Size = 0xE80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE80)]
public unsafe struct LoadManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of DLCR2D::LoadManagerImpl.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the loader</summary>
    [FieldOffset(0x8)]
    [Source("28904E0 stores the allocator from its settings, at 28910AC")]
    public nint Allocator;

    /// <summary>Lock of the list of requests that were not handed to the manager thread yet</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint PendingLock;

    /// <summary>Wakes the thread of the manager</summary>
    [FieldOffset(0x40)]
    [Source("vtable of an embedded DLKR::DLPlainSingleSignal, whose own fields aren't traced")]
    public nint WakeSignal;

    /// <summary>Lock of the commands for the manager thread</summary>
    [FieldOffset(0x50)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint CommandLock;

    /// <summary>First free entry of CommandPool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x88)]
    [Source("constructor 28904E0 clears it when it makes the list")]
    public ulong FreeCommand;

    /// <summary>Allocator of CommandPool</summary>
    [FieldOffset(0x90)]
    [Source("constructor 28904E0 stores the allocator CommandPool was made with")]
    public nint CommandAllocator;

    /// <summary>Memory of the commands for the manager thread</summary>
    [FieldOffset(0x98)]
    [Source("constructor 28904E0 allocates it with 18h bytes for each command and links the entries")]
    public nint CommandPool;

    /// <summary>Oldest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0xA0)]
    [Source("28980D0 stores the new command here if there was none")]
    public nint FirstCommand;

    /// <summary>Newest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("28980D0 links the new command behind it")]
    public nint LastCommand;

    /// <summary>Lock of the table of load requests, which are found by slot number</summary>
    [FieldOffset(0x130)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint RequestSlotLock;

    /// <summary>Last free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x168)]
    [Source("171D70 links a slot that is given back behind it")]
    public nint LastFreeSlot;

    /// <summary>First free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x170)]
    [Source("171D70 takes a slot from here; none left gives the error FFFFFF01")]
    public nint FirstFreeSlot;

    /// <summary>Table of the load requests by slot number, 8 bytes each</summary>
    [FieldOffset(0x178)]
    [Source("171D70 computes the slot number from it, 8 bytes per slot")]
    public nint RequestSlots;

    /// <summary>One ushort per slot that tells old request ids from new ones; never 0</summary>
    [FieldOffset(0x180)]
    [Source("171D70 raises the ushort of a slot that is given back and puts it in the upper half of the request id; 288D064 compares it")]
    public nint SlotGenerations;

    /// <summary>Counts the free blocks in ReadBuffers</summary>
    [FieldOffset(0x188)]
    [Source("constructor 28904E0 makes it with 21DC270, a DLPlainSemaphore, with the number of blocks for both its counts")]
    public fixed byte ReadBufferSemaphore[24];

    /// <summary>Allocator of ReadBuffers</summary>
    [FieldOffset(0x1A0)]
    [Source("constructor 28904E0 stores it with the memory it gave")]
    public nint ReadBufferAllocator;

    /// <summary>Memory of the blocks that packed files are read into</summary>
    [FieldOffset(0x1A8)]
    [Source("constructor 28904E0 allocates it and writes the mark 1234567h and the number of the next free block into each block")]
    public nint ReadBuffers;

    /// <summary>Size of ReadBuffers, in bytes</summary>
    [FieldOffset(0x1B8)]
    [Source("constructor 28904E0 stores the size it asked for")]
    public ulong ReadBuffersSize;

    /// <summary>Number of blocks in ReadBuffers</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor 28904E0 stores it, also the count of the semaphore")]
    public uint ReadBufferCount;

    /// <summary>Distance between two blocks, in bytes; a block starts with a head of 10h bytes</summary>
    [FieldOffset(0x1C8)]
    [Source("constructor 28904E0 steps through the blocks with it")]
    public ulong ReadBufferStride;

    /// <summary>Allocator of the file objects</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor 28904E0 stores the allocator of the loader")]
    public nint FileAllocator;

    /// <summary>First free entry of FileHandlePool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x1D8)]
    [Source("constructor 28904E0 clears it when it makes the list")]
    public ulong FreeFileHandle;

    /// <summary>Allocator of FileHandlePool</summary>
    [FieldOffset(0x1E0)]
    [Source("constructor 28904E0 stores it with the memory it gave")]
    public nint FileHandleAllocator;

    /// <summary>Memory of the open file handles, 50h bytes each</summary>
    [FieldOffset(0x1E8)]
    [Source("constructor 28904E0 allocates it with 50h bytes for each entry")]
    public nint FileHandlePool;

    /// <summary>The memory cache the open files use</summary>
    [FieldOffset(0x1F0)]
    [Source("constructor 28904E0 stores the address of the memory cache at 2A0 of this object")]
    public nint MemoryCache;

    /// <summary>First free entry of DeviceRequestPool; null when all are in use</summary>
    [FieldOffset(0x280)]
    [Source("constructor 28904E0 links all entries behind it")]
    public nint FreeDeviceRequest;

    /// <summary>Allocator of DeviceRequestPool</summary>
    [FieldOffset(0x288)]
    [Source("constructor 28904E0 stores it with the memory it gave")]
    public nint DeviceRequestAllocator;

    /// <summary>Memory of the requests that are posted to the devices, D0h bytes each</summary>
    [FieldOffset(0x290)]
    [Source("constructor 28904E0 allocates it with D0h bytes for each entry")]
    public nint DeviceRequestPool;

    /// <summary>Device named ROM</summary>
    [FieldOffset(0x318)]
    [Source("28904E0 constructs it with the kind 1, named ROM")]
    public FileDevice RomDevice;

    /// <summary>Device named HDD</summary>
    [FieldOffset(0x680)]
    [Source("28904E0 constructs it with the kind 2, named HDD")]
    public FileDevice HddDevice;

    /// <summary>Device that takes over data that is already in memory</summary>
    [FieldOffset(0x9E8)]
    [Source("code at 597B487 constructs it with the kind 5, named MEM; the other two devices get a pointer to it")]
    public FileDevice MemoryDevice;

    /// <summary>True while the queue of blocks to unpack exists</summary>
    [FieldOffset(0xD6F)]
    [Source("constructor 28904E0 makes the queue at D50 only when it isn't set")]
    public bool IsDecompressQueueReady;

    /// <summary>Array of the threads that decompress data, 1A0h bytes each</summary>
    [FieldOffset(0xDA0)]
    [Source("28904E0 hands the same pointer to every device; its clean-up steps through it by 1A0h")]
    public nint DecompressThreads;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0xDA8)]
    [Source("28904E0 ends its loops over DecompressThreads at it")]
    public uint DecompressThreadCount;

    /// <summary>First request that was not handed to the manager thread yet; the list links back to this place when it is empty</summary>
    [FieldOffset(0xDB0)]
    [Source("2891350 takes the whole list from it and posts it to the manager thread")]
    public nint FirstPending;

    /// <summary>Last request that was not handed to the manager thread yet</summary>
    [FieldOffset(0xDB8)]
    [Source("2890480 adds a request behind it")]
    public nint LastPending;

    /// <summary>The thread of the manager</summary>
    [FieldOffset(0xDC0)]
    [Source("28904E0 starts it with the name CR2.Manager")]
    public DLThread Thread;

    /// <summary>True once the loader is being shut down; no more requests are taken</summary>
    [FieldOffset(0xE78)]
    [Source("2891120 and 2891160 set it before they post the end to the manager thread; 171D70 then refuses requests with FFFFFF04")]
    public bool IsClosing;
}
