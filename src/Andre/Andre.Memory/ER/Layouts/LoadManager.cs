using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2D::LoadManagerImpl. Loader of the game's files: spreads the load requests over its devices</summary>
[GameClass("DLCR2D::LoadManagerImpl", Vtable = 0x32A3608, Size = 0xE40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE40)]
public unsafe struct LoadManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the loader</summary>
    [FieldOffset(0x8)]
    [Source("start function 26EFAC0 stores the allocator from its settings at 26F004F; 26F05D0 frees the decompress threads through it")]
    public nint Allocator;

    /// <summary>Lock of the list of requests that were not handed to the manager thread yet</summary>
    [FieldOffset(0x10)]
    [Source("26EFA50 and 26F0470 take it around FirstPending and LastPending; destructor 1A10F0")]
    public DLPlainSpinLock PendingLock;

    /// <summary>Wakes the thread of the manager</summary>
    [FieldOffset(0x20)]
    [Source("the manager thread waits on it; posting a request sets it")]
    public DLPlainSingleSignal WakeSignal;

    /// <summary>Lock of the commands for the manager thread</summary>
    [FieldOffset(0x30)]
    [Source("26F5A10 and 26F5C00 take it around FirstCommand and LastCommand")]
    public DLPlainSpinLock CommandLock;

    /// <summary>Not named yet. Seen: compared with 1; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>First free entry of CommandPool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x48)]
    [Source("26F5C00 puts a finished command back in front of it; 26F5AB0 makes the list with 1A6DD0")]
    public ulong FreeCommand;

    /// <summary>Allocator of CommandPool</summary>
    [FieldOffset(0x50)]
    [Source("1A6DD0 stores the allocator the pool was made with; 26EFAC0 frees the pool through it")]
    public nint CommandAllocator;

    /// <summary>Memory of the commands: next entry, function and argument</summary>
    [FieldOffset(0x58)]
    [Source("1A6DD0 allocates it with 18h bytes for each command")]
    public nint CommandPool;

    /// <summary>Oldest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0x60)]
    [Source("26F5A10 stores the new command here if there was none; 26F5C00 takes the list over")]
    public nint FirstCommand;

    /// <summary>Newest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0x68)]
    [Source("26F5A10 links the new command behind it")]
    public nint LastCommand;

    /// <summary>First command the manager thread has taken over; a command stays until its function reports that it is done</summary>
    [FieldOffset(0x70)]
    [Source("26F5C00 calls each command from here on and takes it out once it returns 1")]
    public nint FirstRunningCommand;

    /// <summary>Last command the manager thread has taken over</summary>
    [FieldOffset(0x78)]
    [Source("26F5C00 links the newly taken commands behind it")]
    public nint LastRunningCommand;

    [FieldOffset(0x80)]
    public uint Unk_80;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+B0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+B0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD0)]
    public uint Unk_D0;

    /// <summary>Not named yet. Seen: compared with DLCR2D::LoadManagerImpl+D0.</summary>
    [FieldOffset(0xD4)]
    public uint Unk_D4;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+D8.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Lock of the table of load requests, which are found by slot number</summary>
    [FieldOffset(0xF0)]
    [Source("1A2720 and 1A2800 take it to get a free request slot, 26F6700 to give one back and raise the number of the slot")]
    public DLPlainLightMutex RequestSlotLock;

    /// <summary>Allocator of RequestSlots</summary>
    [FieldOffset(0x120)]
    [Source("26F6250 stores the allocator RequestSlots was made with; 26EFAC0 frees the table through it")]
    public nint RequestSlotAllocator;

    /// <summary>Last free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x128)]
    [Source("1A2720 clears it with the last free slot")]
    public nint LastFreeSlot;

    /// <summary>First free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x130)]
    [Source("1A2720 takes a slot from here; none left gives the error FFFFFF01")]
    public nint FirstFreeSlot;

    /// <summary>Table of the load requests by slot number, 8 bytes each</summary>
    [FieldOffset(0x138)]
    [Source("1A2720 computes the slot number from it, 8 bytes per slot; 26F6250 allocates it")]
    public nint RequestSlots;

    /// <summary>One ushort per slot that tells old request ids from new ones</summary>
    [FieldOffset(0x140)]
    [Source("1A2720 puts the ushort of the slot in the upper half of the request id; 26EF9F0 compares it")]
    public nint SlotGenerations;

    /// <summary>Counts the free blocks in ReadBuffers</summary>
    [FieldOffset(0x148)]
    [Source("26F68F0 constructs it with the number of blocks for both its counts")]
    public DLPlainSemaphore ReadBufferSemaphore;

    /// <summary>Allocator of ReadBuffers</summary>
    [FieldOffset(0x160)]
    [Source("26F68F0 stores it with the memory it gave")]
    public nint ReadBufferAllocator;

    /// <summary>Memory of the blocks that packed files are read into</summary>
    [FieldOffset(0x168)]
    [Source("26F68F0 allocates it and writes the mark 1234567h and the number of the next free block into each block")]
    public nint ReadBuffers;

    /// <summary>Size of ReadBuffers, in bytes</summary>
    [FieldOffset(0x178)]
    [Source("26F68F0 stores the product of ReadBufferCount and ReadBufferStride")]
    public ulong ReadBuffersSize;

    /// <summary>Number of blocks in ReadBuffers</summary>
    [FieldOffset(0x180)]
    [Source("26F68F0 stores its argument, also the count of the semaphore")]
    public uint ReadBufferCount;

    /// <summary>Distance between two blocks, in bytes; a block starts with a head of 10h bytes</summary>
    [FieldOffset(0x188)]
    [Source("26F68F0 rounds the block size up to 10h and adds 10h")]
    public ulong ReadBufferStride;

    /// <summary>Allocator of the file objects</summary>
    [FieldOffset(0x190)]
    [Source("26F6DC0 stores its argument; 26FB640 frees a closed file through it")]
    public nint FileAllocator;

    /// <summary>First free entry of FileHandlePool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x198)]
    [Source("26F6DC0 clears it when it makes the list")]
    public ulong FreeFileHandle;

    /// <summary>Allocator of FileHandlePool</summary>
    [FieldOffset(0x1A0)]
    [Source("26F6DC0 stores it; 26F05D0 frees the pool through it")]
    public nint FileHandleAllocator;

    /// <summary>Memory of the open file handles, 50h bytes each</summary>
    [FieldOffset(0x1A8)]
    [Source("26F6DC0 allocates it with 50h bytes for each entry")]
    public nint FileHandlePool;

    /// <summary>The memory cache the open files use</summary>
    [FieldOffset(0x1B0)]
    [Source("26F6DC0 stores its argument, the memory cache at 260 of this object")]
    public nint MemoryCache;

    /// <summary>First free entry of ReadJobPool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x1B8)]
    [Source("26F7390 clears it when it makes the list; 26F1C30 puts a finished job back with 1EBD700")]
    public ulong FreeReadJob;

    /// <summary>Allocator of ReadJobPool</summary>
    [FieldOffset(0x1C0)]
    [Source("26F7390 stores it; 26F05D0 frees the pool through it")]
    public nint ReadJobAllocator;

    /// <summary>Memory of the jobs that pass on a block that was read, 38h bytes each</summary>
    [FieldOffset(0x1C8)]
    [Source("26F7390 allocates it with 38h bytes for each job; the count is twice that of ReadBuffers")]
    public nint ReadJobPool;

    /// <summary>Pointers to the device that serves each kind of file</summary>
    [FieldOffset(0x1D8)]
    [Source("26F7510 copies six pointers from 26EFAC0: five times the HDD device, then the MEM device; 26FA160 picks the device of a load by the number in the file")]
    public fixed ulong DevicesByKind[6];

    /// <summary>Pointers to the devices in use, each once</summary>
    [FieldOffset(0x208)]
    [Source("26F7510 stores each device of DevicesByKind once; 26F7650 goes through them")]
    public fixed ulong Devices[6];

    /// <summary>First free entry of DeviceRequestPool; null when all are in use</summary>
    [FieldOffset(0x240)]
    [Source("26F7430 links all entries; 26FA160 takes one for each load")]
    public nint FreeDeviceRequest;

    /// <summary>Allocator of DeviceRequestPool</summary>
    [FieldOffset(0x248)]
    [Source("26F7430 stores it; 26F05D0 frees the pool through it")]
    public nint DeviceRequestAllocator;

    /// <summary>Memory of the requests that are posted to the devices, C8h bytes each</summary>
    [FieldOffset(0x250)]
    [Source("26F7430 allocates it with C8h bytes for each entry")]
    public nint DeviceRequestPool;

    /// <summary>Number of entries in Devices</summary>
    [FieldOffset(0x258)]
    [Source("26F7510 counts the different devices")]
    public int DeviceCount;

    /// <summary>Allocator of the memory cache; null without a cache</summary>
    [FieldOffset(0x260)]
    [Source("26F1220 stores it once the memory cache is made; 26F05D0 frees CacheHeap through it")]
    public nint CacheAllocator;

    /// <summary>The loader the memory cache belongs to</summary>
    [FieldOffset(0x268)]
    [Source("26F1220 stores its argument, the load manager itself")]
    public LoadManager* CacheOwner;

    /// <summary>Memory of the cache, with the used blocks and the free places between them</summary>
    [FieldOffset(0x270)]
    [Source("26F1220 makes it with 26F80C0; 26F8860 moves its blocks together")]
    public nint CacheHeap;

    /// <summary>Size of the memory cache, in bytes</summary>
    [FieldOffset(0x278)]
    [Source("26F1220 stores the size it made CacheHeap with; 26F09B0 throws old files out until 70 percent of it are free")]
    public uint CacheSize;

    /// <summary>Allocator of CacheEntries</summary>
    [FieldOffset(0x280)]
    [Source("destructor 1A10F0 frees CacheEntries through it")]
    public nint CacheEntryAllocator;

    /// <summary>The files in the memory cache</summary>
    [FieldOffset(0x288)]
    [Source("26F09B0 sorts them and drops files from the first on; 30h bytes each")]
    public nint CacheEntries;

    /// <summary>End of the used entries in CacheEntries</summary>
    [FieldOffset(0x290)]
    [Source("26F09B0 computes the count from it and CacheEntries")]
    public nint CacheEntriesEnd;

    /// <summary>End of the memory of CacheEntries</summary>
    [FieldOffset(0x298)]
    [Source("26F1220 compares the room up to it with CacheEntryLimit before it makes more")]
    public nint CacheEntriesCapacityEnd;

    /// <summary>Number of files the cache was made for</summary>
    [FieldOffset(0x2A0)]
    [Source("26F1220 stores its argument and makes room for as many entries")]
    public uint CacheEntryLimit;

    /// <summary>Lock of CacheEntries</summary>
    [FieldOffset(0x2A8)]
    [Source("26F09B0 takes it (offset 48 of the cache) around CacheEntries")]
    public DLPlainLightMutex CacheLock;

    /// <summary>Device of kind 1</summary>
    [FieldOffset(0x2D8)]
    [Source("constructed here with the kind 1")]
    public FileDevice FirstDevice;

    /// <summary>Device of kind 2</summary>
    [FieldOffset(0x640)]
    [Source("constructed here with the kind 2")]
    public FileDevice SecondDevice;

    /// <summary>Device of kind 5</summary>
    [FieldOffset(0x9A8)]
    [Source("constructed here with the kind 5")]
    public FileDevice ThirdDevice;

    /// <summary>True while the queue of blocks to unpack exists</summary>
    [FieldOffset(0xD2F)]
    [Source("1A3CB0 sets it after it made the queue at D10; 26F05D0 clears it after it freed the queue")]
    public bool IsDecompressQueueReady;

    /// <summary>Lock of the queue of blocks to unpack</summary>
    [FieldOffset(0xD30)]
    [Source("destructor 1A10F0; part of the queue at D10 that every device and decompress thread gets")]
    public DLPlainLightMutex DecompressQueueLock;

    /// <summary>Array of the threads that decompress data, 180h bytes each</summary>
    [FieldOffset(0xD60)]
    [Source("array made at start; the devices get the same pointer")]
    public nint DecompressThreads;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0xD68)]
    [Source("bound of the loops over DecompressThreads")]
    public uint DecompressThreadCount;

    /// <summary>First request that was not handed to the manager thread yet; the list links back to this place when it is empty</summary>
    [FieldOffset(0xD70)]
    [Source("26F0470 takes the whole list from it and posts it to the manager thread")]
    public nint FirstPending;

    /// <summary>Last request that was not handed to the manager thread yet</summary>
    [FieldOffset(0xD78)]
    [Source("26EFA50 adds a request behind it")]
    public nint LastPending;

    /// <summary>The thread of the manager</summary>
    [FieldOffset(0xD80)]
    [Source("started with the name CR2.Manager")]
    public DLThread Thread;

    /// <summary>True once the loader is being shut down; no more requests are taken</summary>
    [FieldOffset(0xE38)]
    [Source("26F01E0 and 26F0220 set it; the thread 26F05D0 ends once it is set and nothing is left to do")]
    public bool IsClosing;
}
