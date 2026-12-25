using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2D::FileDevice. A disk or cache of the file loader with its own thread and request queues</summary>
[GameClass("DLCR2D::FileDevice", Vtable = 0x32A3620, Size = 0x368)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x368)]
public unsafe struct FileDevice
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Wakes the thread of the device when requests arrive</summary>
    [FieldOffset(0x8)]
    [Source("the device thread waits on it, posting a request sets it")]
    public DLPlainSingleSignal WakeSignal;

    /// <summary>Lock of the newly posted requests</summary>
    [FieldOffset(0x18)]
    [Source("taken around the posted lists and PostedKinds")]
    public DLPlainLightMutex PostedLock;

    /// <summary>Allocator of the device</summary>
    [FieldOffset(0x48)]
    [Source("constructor argument, used for the lists")]
    public nint Allocator;

    /// <summary>The command queue of the load manager</summary>
    [FieldOffset(0x50)]
    [Source("constructor 26F31B0 stores its argument, the address of offset 20 of the load manager; 26F25A0 calls the memory functions in it")]
    public nint ManagerCommands;

    /// <summary>Pool of the blocks that packed files are read into; shared by all devices</summary>
    [FieldOffset(0x58)]
    [Source("26F2060 takes a block from it with 26F67B0 and reads the file into the block")]
    public nint ReadBufferPool;

    /// <summary>Array of the threads that decompress data</summary>
    [FieldOffset(0x60)]
    [Source("start and post loops step through it by 180h")]
    public nint DecompressThreads;

    /// <summary>The device that writes files into the memory cache</summary>
    [FieldOffset(0x68)]
    [Source("constructor 26F31B0 stores its argument, the device of kind 5; 26F2060 and 26F2420 post what was read without compression to it through 26F1A80")]
    public FileDevice* MemoryDevice;

    /// <summary>The memory cache; null unless this is the memory device</summary>
    [FieldOffset(0x70)]
    [Source("constructor 26F31B0 stores its argument, offset 260 of the load manager for kind 5 and null for the others; the thread 26F36B0 makes room in it")]
    public nint MemoryCache;

    /// <summary>Pool of the jobs that pass a read block on; shared by all devices</summary>
    [FieldOffset(0x78)]
    [Source("26F2060 makes the job for a block that was read with it (26F72F0), 26F29F0 gives the job back")]
    public nint ReadJobPool;

    /// <summary>The load request the device is reading</summary>
    [FieldOffset(0x80)]
    [Source("set to the load request being read")]
    public nint CurrentRequest;

    /// <summary>Queue of the blocks to unpack; shared by all devices</summary>
    [FieldOffset(0x88)]
    [Source("26F2060 puts the job of a packed block into it with 26F2FA0, then wakes the decompress threads")]
    public nint DecompressQueue;

    /// <summary>The file read last; null again once a file was opened or closed</summary>
    [FieldOffset(0x90)]
    [Source("26F1640 sets it after a read; opening (26F2CE0) and closing (26F2C00) files clear it")]
    public nint CurrentFile;

    /// <summary>Lock of the queue of files to open</summary>
    [FieldOffset(0xA0)]
    [Source("taken around the open queue")]
    public DLPlainLightMutex OpenQueueLock;

    /// <summary>Lock of the queue of loads</summary>
    [FieldOffset(0xD0)]
    [Source("taken around the load queue")]
    public DLPlainLightMutex LoadQueueLock;

    /// <summary>Allocator of the open queue</summary>
    [FieldOffset(0x100)]
    [Source("destructor 1A12E0 and constructor 26F31B0 free nodes through it")]
    public nint OpenQueueAllocator;

    /// <summary>Head node of the open queue</summary>
    [FieldOffset(0x108)]
    [Source("constructor 26F31B0 walks the list from it")]
    public nint OpenQueueHead;

    /// <summary>Number of requests in the open queue</summary>
    [FieldOffset(0x110)]
    [Source("raised and lowered with the open queue")]
    public ulong OpenQueueCount;

    /// <summary>First request to close a file; the list links back to this place when it is empty</summary>
    [FieldOffset(0x128)]
    [Source("26F2C00 takes requests off here and closes their files with 26F9610")]
    public nint FirstClose;

    /// <summary>Last request to close a file</summary>
    [FieldOffset(0x130)]
    [Source("26F1C30 adds the posted requests of kind 2 behind it")]
    public nint LastClose;

    /// <summary>Allocator of the load queue</summary>
    [FieldOffset(0x138)]
    [Source("destructor 1A12E0 and constructor 26F31B0 free nodes through it")]
    public nint LoadQueueAllocator;

    /// <summary>Head node of the load queue</summary>
    [FieldOffset(0x140)]
    [Source("26F8EB0 puts a request back in the order of its priority from here")]
    public nint LoadQueueHead;

    /// <summary>Number of requests in the load queue</summary>
    [FieldOffset(0x148)]
    [Source("26F31B0 clears it with the list at 138; raised and lowered with the load queue")]
    public ulong LoadQueueCount;

    /// <summary>First request to write; the list links back to this place when it is empty</summary>
    [FieldOffset(0x160)]
    [Source("26F29F0 takes requests off here and writes their buffer to the file")]
    public nint FirstWrite;

    /// <summary>Last request to write</summary>
    [FieldOffset(0x168)]
    [Source("26F1C30 adds the posted requests of kind 4 behind it")]
    public nint LastWrite;

    /// <summary>First block to write into the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x170)]
    [Source("26F29F0 takes jobs off here, writes the block to the file in the cache and gives the block back")]
    public nint FirstCacheWrite;

    /// <summary>Last block to write into the memory cache</summary>
    [FieldOffset(0x178)]
    [Source("26F1C30 adds the posted jobs of kind 5 behind it")]
    public nint LastCacheWrite;

    /// <summary>First request to let go of a file in the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x180)]
    [Source("26F28D0 takes requests off here and takes their files out of the memory cache with 26F96B0")]
    public nint FirstCacheRelease;

    /// <summary>Last request to let go of a file in the memory cache</summary>
    [FieldOffset(0x188)]
    [Source("26F1C30 adds the posted requests of kind 6 behind it")]
    public nint LastCacheRelease;

    /// <summary>Measured read speed, in bytes per second</summary>
    [FieldOffset(0x190)]
    [Source("ReadBytes times the timer frequency over ReadTicks")]
    public ulong ReadSpeed;

    /// <summary>Bytes read for the speed measurement; not a full total</summary>
    [FieldOffset(0x198)]
    [Source("each finished read adds its size; halved together with ReadTicks before the speed would overflow")]
    public ulong ReadBytes;

    /// <summary>Time spent on ReadBytes, in ticks of the performance counter; not a full total</summary>
    [FieldOffset(0x1A0)]
    [Source("each finished read adds its time; halved together with ReadBytes")]
    public ulong ReadTicks;

    /// <summary>When the last read started, in ticks of the performance counter</summary>
    [FieldOffset(0x1A8)]
    [Source("performance counter taken before a read")]
    public ulong ReadStartTick;

    /// <summary>First and last entry of the newly posted requests of each kind: 1 open, 2 close, 3 load, 4 write, 5 write to the cache, 6 let go of a cached file</summary>
    [FieldOffset(0x220)]
    [Source("26F1C30 takes list n from 220 plus n times 16 when bit n of PostedKinds is set; 26F1A80 appends to list 5")]
    public fixed ulong PostedLists[14];

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x290)]
    public uint Unk_290;

    /// <summary>Bit for each kind of request posted since the thread last looked</summary>
    [FieldOffset(0x294)]
    [Source("posting sets the bit of the list; the thread clears it")]
    public uint PostedKinds;

    /// <summary>Kind of the device; 1, 2 or 5</summary>
    [FieldOffset(0x298)]
    [Source("constructor argument: 1, 2 or 5 in the load manager")]
    public int DeviceKind;

    /// <summary>Extra wait in each loop of the thread, in microseconds; rounded up to whole milliseconds, 0 for none</summary>
    [FieldOffset(0x29C)]
    [Source("the thread loop 26F36B0 passes it to 1F0DFF0, which adds 999 and divides by 1000 before the sleep")]
    public uint LoopSleep;

    /// <summary>Most bytes read at once</summary>
    [FieldOffset(0x2A0)]
    [Source("limits the bytes of one read")]
    public uint ReadBlockSize;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0x2A4)]
    [Source("bound of the loops over DecompressThreads")]
    public uint DecompressThreadCount;

    /// <summary>True while no more files can be opened until one is closed</summary>
    [FieldOffset(0x2A8)]
    [Source("set when a file cannot be opened for lack of file objects; cleared when one is closed or the device has nothing left to do")]
    public bool IsOpenStalled;

    /// <summary>True while no memory can be had for the file to load</summary>
    [FieldOffset(0x2A9)]
    [Source("26F25A0 sets it when the memory for a load could not be had, tries ten more times and then only once per turn; any success clears it")]
    public bool IsOutOfMemory;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2AA)]
    public byte Unk_2AA;

    /// <summary>True once files were taken out of the memory cache</summary>
    [FieldOffset(0x2AB)]
    [Source("26F28D0 sets it when files left the cache; the thread 26F36B0 then moves the blocks of the cache together")]
    public bool HasReleasedCache;

    /// <summary>True while the thread of the device is to go on</summary>
    [FieldOffset(0x2AC)]
    [Source("the thread loop ends when it is cleared")]
    public bool IsRunning;

    /// <summary>The thread of the device</summary>
    [FieldOffset(0x2B0)]
    [Source("started with the name CR2.Device")]
    public DLThread Thread;
}
