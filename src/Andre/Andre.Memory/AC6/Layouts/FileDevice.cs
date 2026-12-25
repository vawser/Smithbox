using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLCR2D::FileDevice. Its size isn't known: the struct ends at the last field found. A disk or cache of the file loader with its own thread and request queues</summary>
[GameClass("DLCR2D::FileDevice")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x368)]
public unsafe struct FileDevice
{
    /// <summary>Wakes the thread of the device when requests arrive</summary>
    [FieldOffset(0x8)]
    [Source("vtable of an embedded DLKR::DLPlainSingleSignal, whose own fields aren't traced")]
    public nint WakeSignal;

    /// <summary>Lock of the newly posted requests</summary>
    [FieldOffset(0x18)]
    [Source("taken around the posted lists and PostedKinds; seen in 382E80 and 32CFFE0")]
    public DLPlainLightMutex PostedLock;

    /// <summary>Allocator of the loader</summary>
    [FieldOffset(0x48)]
    [Source("constructor 32D15E0 stores its second argument, for which 32CD560 passes the allocator from the settings of the load manager")]
    public nint Allocator;

    /// <summary>The command queue of the load manager</summary>
    [FieldOffset(0x50)]
    [Source("constructor 32D15E0 stores its argument, the address of offset 40 of the load manager; 32D0930 calls the memory functions in it")]
    public nint ManagerCommands;

    /// <summary>Pool of the blocks that packed files are read into; shared by all devices</summary>
    [FieldOffset(0x58)]
    [Source("32D0410 takes a block from it with 32D6020 and reads the file into the block")]
    public nint ReadBufferPool;

    /// <summary>Array of the threads that unpack data; shared by all devices</summary>
    [FieldOffset(0x60)]
    [Source("32D15E0 stores its argument; 32D0410 steps through it by 1A0h and wakes each thread")]
    public nint DecompressThreads;

    /// <summary>The device that writes files into the memory cache</summary>
    [FieldOffset(0x68)]
    [Source("constructor 32D15E0 stores its argument, the device of kind 5; 32D0410 and 32D07C0 post what was read without compression to it through 32CFE30")]
    public FileDevice* MemoryDevice;

    /// <summary>The memory cache; null unless this is the memory device</summary>
    [FieldOffset(0x70)]
    [Source("constructor 32D15E0 stores its argument, offset 2A0 of the load manager for kind 5 and null for the others; the thread 32D1AE0 makes room in it")]
    public nint MemoryCache;

    /// <summary>Pool of the jobs that pass a read block on; shared by all devices</summary>
    [FieldOffset(0x78)]
    [Source("32D0410 makes the job for a block that was read with it (32D6C40), 32D0DA0 gives the job back")]
    public nint ReadJobPool;

    /// <summary>The load request the device is reading</summary>
    [FieldOffset(0x80)]
    [Source("set to the load request being read; seen in 32D0930 and 32D1AE0")]
    public nint CurrentRequest;

    /// <summary>Queue of the blocks to unpack; shared by all devices</summary>
    [FieldOffset(0x88)]
    [Source("32D0410 puts the job of a packed block into it with 32D1310, then wakes the decompress threads")]
    public nint DecompressQueue;

    /// <summary>The file read last; null again once a file was opened or closed</summary>
    [FieldOffset(0x90)]
    [Source("32CF9F0 sets it after a read; opening (32D1090) and closing (32D0FB0) files and cache releases (32D0C80) clear it")]
    public nint CurrentFile;

    /// <summary>Lock of the queue of files to open</summary>
    [FieldOffset(0xA0)]
    [Source("taken around the open queue; seen in 382E80 and 32CFFE0")]
    public DLPlainLightMutex OpenQueueLock;

    /// <summary>Lock of the queue of loads</summary>
    [FieldOffset(0xD0)]
    [Source("taken around the load queue; seen in 382E80 and 32CFFE0")]
    public DLPlainLightMutex LoadQueueLock;

    /// <summary>Allocator of the open queue</summary>
    [FieldOffset(0x100)]
    [Source("destructor 382E80 and constructor 32D15E0 free nodes through it")]
    public nint OpenQueueAllocator;

    /// <summary>Head node of the open queue</summary>
    [FieldOffset(0x108)]
    [Source("constructor 32D15E0 walks the list from it")]
    public nint OpenQueueHead;

    /// <summary>Number of requests in the open queue</summary>
    [FieldOffset(0x110)]
    [Source("raised and lowered with the open queue; seen in 32D1AE0")]
    public ulong OpenQueueCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x118)]
    public nint DLNonCopyable;

    /// <summary>First request to close a file; the list links back to this place when it is empty</summary>
    [FieldOffset(0x128)]
    [Source("32D0FB0 takes requests off here and closes their files with 32D9410")]
    public nint FirstClose;

    /// <summary>Allocator of the load queue</summary>
    [FieldOffset(0x138)]
    [Source("destructor 382E80 and constructor 32D15E0 free nodes through it")]
    public nint LoadQueueAllocator;

    /// <summary>Head node of the load queue</summary>
    [FieldOffset(0x140)]
    [Source("32D8A80 puts a request back in the order of its priority from here")]
    public nint LoadQueueHead;

    /// <summary>Number of requests in the load queue</summary>
    [FieldOffset(0x148)]
    [Source("32D15E0 clears it with the list at 138; raised and lowered with the load queue")]
    public ulong LoadQueueCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x150)]
    public nint DLNonCopyable_150;

    /// <summary>First request to write; the list links back to this place when it is empty</summary>
    [FieldOffset(0x160)]
    [Source("32D0DA0 takes requests off here and writes their buffer to the file")]
    public nint FirstWrite;

    /// <summary>First block to write into the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x170)]
    [Source("32D0DA0 takes jobs off here, writes the block to the file in the cache and gives the block back")]
    public nint FirstCacheWrite;

    /// <summary>Last block to write into the memory cache</summary>
    [FieldOffset(0x178)]
    [Source("32CFFE0 adds the posted jobs of kind 5 behind it")]
    public nint LastCacheWrite;

    /// <summary>First request to let go of a file in the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x180)]
    [Source("32D0C80 takes requests off here and takes their files out of the memory cache with 32D94B0")]
    public nint FirstCacheRelease;

    /// <summary>Measured read speed, in bytes per second</summary>
    [FieldOffset(0x190)]
    [Source("ReadBytes times the timer frequency over ReadTicks; seen in 32D0360")]
    public ulong ReadSpeed;

    /// <summary>Bytes read for the speed measurement; not a full total</summary>
    [FieldOffset(0x198)]
    [Source("each finished read adds its size; halved together with ReadTicks before the speed would overflow; seen in 32D0360")]
    public ulong ReadBytes;

    /// <summary>Time spent on ReadBytes, in ticks of the performance counter; not a full total</summary>
    [FieldOffset(0x1A0)]
    [Source("each finished read adds its time; halved together with ReadBytes; seen in 32D0360")]
    public ulong ReadTicks;

    /// <summary>When the last read started, in ticks of the performance counter</summary>
    [FieldOffset(0x1A8)]
    [Source("performance counter taken before a read; seen in 32CF9F0 and 32D0360")]
    public ulong ReadStartTick;

    /// <summary>First posted request to open a file; the list links back to this place when it is empty</summary>
    [FieldOffset(0x230)]
    [Source("32D6FA0 posts the lists from 220 on by the number of the kind, 10h bytes each; 32CFFE0 moves kind 1 to the open queue")]
    public nint FirstPostedOpen;

    /// <summary>First posted request to close a file; the list links back to this place when it is empty</summary>
    [FieldOffset(0x240)]
    [Source("32CFFE0 moves the list of kind 2 to FirstClose")]
    public nint FirstPostedClose;

    /// <summary>First posted load; the list links back to this place when it is empty</summary>
    [FieldOffset(0x250)]
    [Source("32CFFE0 moves the list of kind 3 to the load queue")]
    public nint FirstPostedLoad;

    /// <summary>First posted request to write; the list links back to this place when it is empty</summary>
    [FieldOffset(0x260)]
    [Source("32CFFE0 moves the list of kind 4 to FirstWrite")]
    public nint FirstPostedWrite;

    /// <summary>First posted block for the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x270)]
    [Source("32CFFE0 moves the list of kind 5 to FirstCacheWrite")]
    public nint FirstPostedCacheWrite;

    /// <summary>First posted request to let go of a file in the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x280)]
    [Source("32CFFE0 moves the list of kind 6 to FirstCacheRelease")]
    public nint FirstPostedCacheRelease;

    /// <summary>Bit for each kind of request that the manager thread is yet to post; the same numbers as in PostedKinds</summary>
    [FieldOffset(0x290)]
    [Source("32D6FA0, on the manager thread, moves the list of each bit to the posted lists and clears it")]
    public uint WaitingKinds;

    /// <summary>Bit for each kind of request posted since the thread last looked: 1 open, 2 close, 3 load, 4 write, 5 write into the memory cache, 6 release from the memory cache</summary>
    [FieldOffset(0x294)]
    [Source("32D6FA0 sets the bit of each list it posts; 32CFFE0 takes the lists by its bits and clears it")]
    public uint PostedKinds;

    /// <summary>Kind of device: 1 ROM, 2 HDD, 5 the memory cache</summary>
    [FieldOffset(0x298)]
    [Source("32D15E0 stores the kind it is made with (1, 2 or 5) and puts its name, ROM, HDD or MEM, into the thread name CR2.Device")]
    public int DeviceKind;

    /// <summary>Extra wait in each loop of the thread, in microseconds; rounded up to whole milliseconds, 0 for none</summary>
    [FieldOffset(0x29C)]
    [Source("the thread 32D1AE0 adds it to its wait")]
    public uint LoopSleep;

    /// <summary>Most bytes read at once</summary>
    [FieldOffset(0x2A0)]
    [Source("limits the bytes of one read; seen in 32D0410 and 32D07C0")]
    public uint ReadBlockSize;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0x2A4)]
    [Source("bound of the loops over DecompressThreads; seen in 32D0410")]
    public uint DecompressThreadCount;

    /// <summary>True while no more files can be opened until one is closed</summary>
    [FieldOffset(0x2A8)]
    [Source("32D1090 sets it when opening a file gives the error FFFFFF0E, and opens nothing while it is set; closing (32D0FB0), a cache release (32D0C80) and an idle turn (32D1AE0) clear it")]
    public bool IsOpenStalled;

    /// <summary>True after no memory could be had for a load, until a load is finished or given up</summary>
    [FieldOffset(0x2A9)]
    [Source("32D0930 sets it when the memory for a load could not be had, tries ten more times and then only once per turn; a load that is finished or given up clears it")]
    public bool IsOutOfMemory;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2AA)]
    public byte Unk_2AA;

    /// <summary>True once files were taken out of the memory cache</summary>
    [FieldOffset(0x2AB)]
    [Source("32D0C80 sets it when files left the cache; the thread 32D1AE0 then moves the blocks of the cache together")]
    public bool HasReleasedCache;

    /// <summary>True while the thread of the device is to go on</summary>
    [FieldOffset(0x2AC)]
    [Source("the thread loop ends when it is cleared; seen in 32D1AE0")]
    public bool IsRunning;

    /// <summary>The thread of the device</summary>
    [FieldOffset(0x2B0)]
    [Source("32D15E0 constructs it with the name CR2.Device and starts it")]
    public DLThread Thread;
}
