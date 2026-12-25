using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLCR2D::LoadManagerImpl. Its size isn't known: the struct ends at the last field found. Loader of the game's files: spreads the load requests over its devices</summary>
[GameClass("DLCR2D::LoadManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE79)]
public unsafe struct LoadManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of DLCR2D::LoadManagerImpl.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Allocator of the loader</summary>
    [FieldOffset(0x8)]
    [Source("start function 32CD560 stores the allocator from its settings at 32CDAEF; 32CE760 frees the decompress threads through it")]
    public nint Allocator;

    /// <summary>Lock of the list of requests that were not handed to the manager thread yet</summary>
    [FieldOffset(0x10)]
    [Source("32CD4F0 and 32CE2A0 take it around the pending requests")]
    public DLPlainLightMutex PendingLock;

    /// <summary>Wakes the thread of the manager</summary>
    [FieldOffset(0x40)]
    [Source("vtable of an embedded DLKR::DLPlainSingleSignal, whose own fields aren't traced")]
    public nint WakeSignal;

    /// <summary>Lock of the commands that wait for the manager thread</summary>
    [FieldOffset(0x50)]
    [Source("32D4FF0 and 32D5200 take it (offset 10 of the queue) around FirstCommand and LastCommand")]
    public DLPlainLightMutex CommandLock;

    /// <summary>Not named yet. Seen: compared with 1; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>First free entry of CommandPool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x88)]
    [Source("32D5200 puts a finished command back in front of it; 32D5090 makes the list with 395540")]
    public ulong FreeCommand;

    /// <summary>Allocator of CommandPool</summary>
    [FieldOffset(0x90)]
    [Source("395540 stores the allocator the pool was made with; 32CD560 frees the pool through it")]
    public nint CommandAllocator;

    /// <summary>Memory of the commands: next entry, function and argument</summary>
    [FieldOffset(0x98)]
    [Source("395540 allocates it with 18h bytes for each command")]
    public nint CommandPool;

    /// <summary>Oldest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0xA0)]
    [Source("32D4FF0 stores the new command here if there was none; 32D5200 takes the list over")]
    public nint FirstCommand;

    /// <summary>Newest command that waits for the manager thread; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("32D4FF0 links the new command behind it")]
    public nint LastCommand;

    /// <summary>First command the manager thread has taken over; a command stays until its function reports that it is done</summary>
    [FieldOffset(0xB0)]
    [Source("32D5200 calls each command from here on and takes it out once it returns 1")]
    public nint FirstRunningCommand;

    /// <summary>Last command the manager thread has taken over</summary>
    [FieldOffset(0xB8)]
    [Source("32D5200 links the newly taken commands behind it")]
    public nint LastRunningCommand;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    /// <summary>Function asked before memory is taken for a file; null for none</summary>
    [FieldOffset(0xC8)]
    [Source("32D5090 stores it from the settings; 32D0930 calls it with the allocator and the size before it takes the memory for a file, and waits when it says no")]
    public nint AllocationCheck;

    /// <summary>Extra argument of AllocationCheck</summary>
    [FieldOffset(0xD0)]
    [Source("32D5090 stores it from the settings; 32D0930 passes it to AllocationCheck as the last argument")]
    public nint AllocationCheckData;

    /// <summary>Function called when no memory was left for a file; null for none</summary>
    [FieldOffset(0xD8)]
    [Source("32D5090 stores it from the settings; 32D0930 calls it with the allocator and the size when the memory could not be had")]
    public nint OutOfMemoryHandler;

    /// <summary>Extra argument of OutOfMemoryHandler</summary>
    [FieldOffset(0xE0)]
    [Source("32D5090 stores it from the settings; 32D0930 passes it to OutOfMemoryHandler as the last argument")]
    public nint OutOfMemoryHandlerData;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+F0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+F0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x110)]
    public uint Unk_110;

    /// <summary>Not named yet. Seen: compared with DLCR2D::LoadManagerImpl+110.</summary>
    [FieldOffset(0x114)]
    public uint Unk_114;

    /// <summary>Not named yet. Seen: set to a pointer to DLCR2D::LoadManagerImpl+118.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Lock of the table of load requests, which are found by slot number</summary>
    [FieldOffset(0x130)]
    [Source("387E40 and 387A80 take it to get a free request slot, 32D5F40 to give one back and raise the number of the slot")]
    public DLPlainLightMutex RequestSlotLock;

    /// <summary>Allocator of RequestSlots</summary>
    [FieldOffset(0x160)]
    [Source("32D58E0 stores the allocator RequestSlots was made with; 32CD560 frees the table through it")]
    public nint RequestSlotAllocator;

    /// <summary>Last free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x168)]
    [Source("387E40 clears it with the last free slot")]
    public nint LastFreeSlot;

    /// <summary>First free slot of RequestSlots; null when all are in use</summary>
    [FieldOffset(0x170)]
    [Source("387E40 takes a slot from here; none left gives the error FFFFFF01")]
    public nint FirstFreeSlot;

    /// <summary>Table of the load requests by slot number, 8 bytes each</summary>
    [FieldOffset(0x178)]
    [Source("387E40 computes the slot number from it, 8 bytes per slot; 32D58E0 allocates it")]
    public nint RequestSlots;

    /// <summary>One ushort per slot that tells old request ids from new ones</summary>
    [FieldOffset(0x180)]
    [Source("387E40 puts the ushort of the slot in the upper half of the request id; 32CD490 compares it")]
    public nint SlotGenerations;

    /// <summary>Counts the free blocks in ReadBuffers</summary>
    [FieldOffset(0x188)]
    [Source("32D6160 constructs it with the number of blocks for both its counts")]
    public DLPlainSemaphore ReadBufferSemaphore;

    /// <summary>Allocator of ReadBuffers</summary>
    [FieldOffset(0x1A0)]
    [Source("32D6160 stores it with the memory it gave")]
    public nint ReadBufferAllocator;

    /// <summary>Memory of the blocks that packed files are read into</summary>
    [FieldOffset(0x1A8)]
    [Source("32D6160 allocates it and writes the mark 1234567h and the place of the next free block into each block")]
    public nint ReadBuffers;

    /// <summary>First free block of ReadBuffers: its byte offset divided by 16 in the lower 22 bits, a change counter in the upper 10</summary>
    [FieldOffset(0x1B0)]
    [Source("32D6160 clears it; 32D6020 multiplies the lower 22 bits by 16 to get the block, swaps them for the entry of the next free one and adds 1 to the upper 10")]
    public uint FreeReadBuffer;

    /// <summary>Size of ReadBuffers, in bytes</summary>
    [FieldOffset(0x1B8)]
    [Source("32D6160 stores the product of ReadBufferCount and ReadBufferStride")]
    public ulong ReadBuffersSize;

    /// <summary>Number of blocks in ReadBuffers</summary>
    [FieldOffset(0x1C0)]
    [Source("32D6160 stores its argument, also the count of the semaphore")]
    public uint ReadBufferCount;

    /// <summary>Distance between two blocks, in bytes; a block starts with a head of 10h bytes</summary>
    [FieldOffset(0x1C8)]
    [Source("32D6160 rounds the block size up to 10h and adds 10h")]
    public ulong ReadBufferStride;

    /// <summary>Allocator of the file objects</summary>
    [FieldOffset(0x1D0)]
    [Source("32D6700 stores its argument; 32DB8C0 frees a closed file through it")]
    public nint FileAllocator;

    /// <summary>First free entry of FileHandlePool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x1D8)]
    [Source("32D6700 clears it when it makes the list")]
    public ulong FreeFileHandle;

    /// <summary>Allocator of FileHandlePool</summary>
    [FieldOffset(0x1E0)]
    [Source("32D6700 stores it; 32CE760 frees the pool through it")]
    public nint FileHandleAllocator;

    /// <summary>Memory of the open file handles, 50h bytes each</summary>
    [FieldOffset(0x1E8)]
    [Source("32D6700 allocates it with 50h bytes for each entry")]
    public nint FileHandlePool;

    /// <summary>The memory cache, the part of this object from CacheAllocator on</summary>
    [FieldOffset(0x1F0)]
    [Source("32D6700 stores its argument, offset 2A0 of the load manager")]
    public nint MemoryCache;

    /// <summary>First free entry of ReadJobPool: its byte offset in the lower half, a change counter in the upper half</summary>
    [FieldOffset(0x1F8)]
    [Source("start function 32CD560 passes it to the pool it makes and to the devices")]
    public ulong FreeReadJob;

    /// <summary>Allocator of ReadJobPool</summary>
    [FieldOffset(0x200)]
    [Source("32D6CE0 stores it; 32CE760 frees the pool through it")]
    public nint ReadJobAllocator;

    /// <summary>Memory of the jobs that pass on a block that was read, 38h bytes each</summary>
    [FieldOffset(0x208)]
    [Source("32D6CE0 allocates it with 38h bytes for each job; the count is twice that of ReadBuffers")]
    public nint ReadJobPool;

    /// <summary>The pool of blocks the jobs give their block back to</summary>
    [FieldOffset(0x210)]
    [Source("32D6CE0 stores its argument, offset 188 of the load manager")]
    public nint ReadBufferPool;

    /// <summary>Pointers to the device that serves each kind of file</summary>
    [FieldOffset(0x218)]
    [Source("32D6E60 copies six pointers from 32CD560: five times the HDD device, then the MEM device; 32DA320 picks the device of a load by the number in the file")]
    public fixed ulong DevicesByKind[6];

    /// <summary>Pointers to the devices in use, each once</summary>
    [FieldOffset(0x248)]
    [Source("32D6E60 stores each device of DevicesByKind once; 32D6FA0 goes through them")]
    public fixed ulong Devices[6];

    /// <summary>Not named yet. Seen: returned by 32D32B0; returned by 32CA0B0; returned by 32C97C0.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>First free entry of DeviceRequestPool; null when all are in use</summary>
    [FieldOffset(0x280)]
    [Source("32D6D80 links all entries; 32DA320 takes one for each load")]
    public nint FreeDeviceRequest;

    /// <summary>Allocator of DeviceRequestPool</summary>
    [FieldOffset(0x288)]
    [Source("32D6D80 stores it; 32CE760 frees the pool through it")]
    public nint DeviceRequestAllocator;

    /// <summary>Memory of the requests that are posted to the devices, D0h bytes each</summary>
    [FieldOffset(0x290)]
    [Source("32D6D80 allocates it with D0h bytes for each entry")]
    public nint DeviceRequestPool;

    /// <summary>Number of entries in Devices</summary>
    [FieldOffset(0x298)]
    [Source("32D6E60 counts the different devices")]
    public int DeviceCount;

    /// <summary>Allocator of the memory cache; null without a cache</summary>
    [FieldOffset(0x2A0)]
    [Source("32CF3D0 stores it once the memory cache is made; 32CE760 frees CacheHeap through it")]
    public nint CacheAllocator;

    /// <summary>The loader the memory cache belongs to</summary>
    [FieldOffset(0x2A8)]
    [Source("32CF3D0 stores its argument, the load manager itself")]
    public LoadManager* CacheOwner;

    /// <summary>Memory of the cache, with the used blocks and the free places between them</summary>
    [FieldOffset(0x2B0)]
    [Source("32CF3D0 makes it with 32D7A20; 32D8130 moves its blocks together")]
    public nint CacheHeap;

    /// <summary>Size of the memory cache, in bytes</summary>
    [FieldOffset(0x2B8)]
    [Source("32CF3D0 stores the size it made CacheHeap with; 32CEB60 throws old files out until 70 percent of it are free")]
    public uint CacheSize;

    /// <summary>Allocator of CacheEntries</summary>
    [FieldOffset(0x2C0)]
    [Source("destructor 382C10 frees CacheEntries through it")]
    public nint CacheEntryAllocator;

    /// <summary>The files in the memory cache</summary>
    [FieldOffset(0x2C8)]
    [Source("32CEB60 sorts them and drops files from the first on; 30h bytes each")]
    public nint CacheEntries;

    /// <summary>Number of files the cache was made for</summary>
    [FieldOffset(0x2E0)]
    [Source("32CF3D0 stores its argument and makes room for as many entries")]
    public uint CacheEntryLimit;

    /// <summary>Lock of CacheEntries</summary>
    [FieldOffset(0x2E8)]
    [Source("32CEB60 takes it (offset 48 of the cache) around CacheEntries")]
    public DLPlainLightMutex CacheLock;

    /// <summary>The device ROM (kind 1); it is not in DevicesByKind</summary>
    [FieldOffset(0x318)]
    [Source("constructed here with the kind 1; seen in 32CD560")]
    public FileDevice FirstDevice;

    /// <summary>The device HDD (kind 2), which reads the game's files</summary>
    [FieldOffset(0x680)]
    [Source("constructed here with the kind 2; seen in 32CD560")]
    public FileDevice SecondDevice;

    /// <summary>The device MEM (kind 5), which writes files into the memory cache</summary>
    [FieldOffset(0x9E8)]
    [Source("constructed here with the kind 5; seen in 32CD560")]
    public FileDevice ThirdDevice;

    /// <summary>True while the queue of blocks to unpack exists</summary>
    [FieldOffset(0xD6F)]
    [Source("38AF40 sets it after it made the queue at D50; 32CE760 clears it after it freed the queue")]
    public bool IsDecompressQueueReady;

    /// <summary>Array of the threads that unpack data, 1A0h bytes each</summary>
    [FieldOffset(0xDA0)]
    [Source("32CD560 allocates it with 1A0h bytes for each thread; the devices get the same pointer")]
    public nint DecompressThreads;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0xDA8)]
    [Source("bound of the loops over DecompressThreads; seen in 32C9800 and 32CA0F0")]
    public uint DecompressThreadCount;

    /// <summary>First request that was not handed to the manager thread yet; the list links back to this place when it is empty</summary>
    [FieldOffset(0xDB0)]
    [Source("32CE2A0 takes the whole list from it and posts it to the manager thread")]
    public nint FirstPending;

    /// <summary>Last request that was not handed to the manager thread yet</summary>
    [FieldOffset(0xDB8)]
    [Source("32CD4F0 adds a request behind it")]
    public nint LastPending;

    /// <summary>The thread of the manager</summary>
    [FieldOffset(0xDC0)]
    [Source("started with the name CR2.Manager; seen in 32CD560 and 32CDC70")]
    public DLThread Thread;

    /// <summary>True once the loader is being shut down; no more requests are taken</summary>
    [FieldOffset(0xE78)]
    [Source("32CDC30 and 32CDC70 set it; the thread 32CE760 ends once it is set and nothing is left to do")]
    public bool IsClosing;
}
