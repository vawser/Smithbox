using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLCR2D::FileDevice. A disk or cache of the file loader with its own thread and request queues</summary>
[GameClass("DLCR2D::FileDevice", Size = 0x368)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x368)]
public unsafe struct FileDevice
{
    /// <summary>Wakes the thread of the device when requests arrive</summary>
    [FieldOffset(0x8)]
    [Source("vtable of an embedded DLKR::DLPlainSingleSignal, whose own fields aren't traced")]
    public nint WakeSignal;

    /// <summary>Lock of the newly posted requests</summary>
    [FieldOffset(0x18)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint PostedLock;

    /// <summary>Allocator of the device</summary>
    [FieldOffset(0x48)]
    [Source("constructor 2895010 stores its argument")]
    public nint Allocator;

    /// <summary>The command queue of the load manager</summary>
    [FieldOffset(0x50)]
    [Source("constructor 2895010 stores its argument, the address of offset 40 of the load manager (2890CFC)")]
    public nint ManagerCommands;

    /// <summary>Pool of the blocks that packed files are read into; shared by all devices</summary>
    [FieldOffset(0x58)]
    [Source("2893830 waits on it, takes a block from it and reads the file into the block")]
    public nint ReadBufferPool;

    /// <summary>Array of the threads that decompress data, 1A0h bytes each</summary>
    [FieldOffset(0x60)]
    [Source("2893830 steps through it by 1A0h to wake the threads")]
    public nint DecompressThreads;

    /// <summary>The device that takes over data that needs no unpacking</summary>
    [FieldOffset(0x68)]
    [Source("constructor 2895010 stores its argument, the device MEM of the load manager; 2893830 and 2893C50 post what was read without compression to it through 2893250")]
    public FileDevice* MemoryDevice;

    /// <summary>Pool of the jobs that pass a read block on; shared by all devices</summary>
    [FieldOffset(0x78)]
    [Source("2899C80 makes the job for a block that was read with it, 28997C0 gives the job back")]
    public nint ReadJobPool;

    /// <summary>The load request the device is working on; null for none</summary>
    [FieldOffset(0x80)]
    [Source("constructor 2895010 clears it; the thread loop 28953E0 only sleeps while it is null")]
    public nint CurrentRequest;

    /// <summary>Queue of the blocks to unpack; shared by all devices</summary>
    [FieldOffset(0x88)]
    [Source("2893830 puts the job of a packed block into it with 2894CF0, then wakes the decompress threads")]
    public nint DecompressQueue;

    /// <summary>The file read last; null again once a file was opened or closed</summary>
    [FieldOffset(0x90)]
    [Source("2892D30 sets it after a read; opening (28947C0) and closing (28942A0) files clear it")]
    public nint CurrentFile;

    /// <summary>Lock of the queue of files to open</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint OpenQueueLock;

    /// <summary>Lock of the queue of loads</summary>
    [FieldOffset(0xD0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint LoadQueueLock;

    /// <summary>Allocator of the open queue</summary>
    [FieldOffset(0x100)]
    [Source("28947C0 frees the node it took off through it")]
    public nint OpenQueueAllocator;

    /// <summary>First node of the open queue</summary>
    [FieldOffset(0x108)]
    [Source("28947C0 takes the first request off here")]
    public nint OpenQueueHead;

    /// <summary>Number of requests in the open queue</summary>
    [FieldOffset(0x110)]
    [Source("28947C0 stops at 0 and lowers it for each request it takes")]
    public ulong OpenQueueCount;

    /// <summary>First request to close a file; the list links back to this place when it is empty</summary>
    [FieldOffset(0x128)]
    [Source("the thread 28953E0 only ends when the list is empty; 2893400 fills it with the posted requests of kind 2")]
    public nint FirstClose;

    /// <summary>Last request to close a file</summary>
    [FieldOffset(0x130)]
    [Source("2893400 adds the posted requests of kind 2 behind it")]
    public nint LastClose;

    /// <summary>Allocator of the load queue</summary>
    [FieldOffset(0x138)]
    [Source("2893DC0 frees the node it took off through it")]
    public nint LoadQueueAllocator;

    /// <summary>First node of the load queue</summary>
    [FieldOffset(0x140)]
    [Source("2893DC0 takes the first request off here")]
    public nint LoadQueueHead;

    /// <summary>Number of requests in the load queue</summary>
    [FieldOffset(0x148)]
    [Source("2893DC0 stops at 0 and lowers it for each request it takes")]
    public ulong LoadQueueCount;

    /// <summary>First request to write; the list links back to this place when it is empty</summary>
    [FieldOffset(0x160)]
    [Source("2894430 takes requests off here and writes their buffer to the file")]
    public nint FirstWrite;

    /// <summary>Last request to write</summary>
    [FieldOffset(0x168)]
    [Source("2893400 adds the posted requests of kind 4 behind it")]
    public nint LastWrite;

    /// <summary>First block to write into the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x170)]
    [Source("2894430 takes jobs off here and writes their block to the file in the cache")]
    public nint FirstCacheWrite;

    /// <summary>Last block to write into the memory cache</summary>
    [FieldOffset(0x178)]
    [Source("2893400 adds the posted jobs of kind 5 behind it")]
    public nint LastCacheWrite;

    /// <summary>First request to let go of a file in the memory cache; the list links back to this place when it is empty</summary>
    [FieldOffset(0x180)]
    [Source("28942A0 takes requests off here and takes their files out of the memory cache")]
    public nint FirstCacheRelease;

    /// <summary>Last request to let go of a file in the memory cache</summary>
    [FieldOffset(0x188)]
    [Source("2893400 adds the posted requests of kind 6 behind it")]
    public nint LastCacheRelease;

    /// <summary>Measured read speed, in bytes per second</summary>
    [FieldOffset(0x190)]
    [Source("2892D30 stores ReadBytes times the timer frequency over ReadTicks")]
    public ulong ReadSpeed;

    /// <summary>Bytes read for the speed measurement; not a full total</summary>
    [FieldOffset(0x198)]
    [Source("2892D30 adds the size of each finished read; halved together with ReadTicks before the speed would overflow")]
    public ulong ReadBytes;

    /// <summary>Time spent on ReadBytes, in ticks of the performance counter; not a full total</summary>
    [FieldOffset(0x1A0)]
    [Source("2892D30 adds the time of each finished read; halved together with ReadBytes")]
    public ulong ReadTicks;

    /// <summary>When the last read started, in ticks of the performance counter</summary>
    [FieldOffset(0x1A8)]
    [Source("2892D30 stores the performance counter before a read")]
    public ulong ReadStartTick;

    /// <summary>First and last entry of the newly posted requests of each kind, 7 kinds</summary>
    [FieldOffset(0x220)]
    [Source("2893400 takes list n from 220 plus n times 16 when bit n of PostedKinds is set; 2893250 appends to list 5")]
    public fixed ulong PostedLists[14];

    /// <summary>Bit for each kind of request posted since the thread last looked</summary>
    [FieldOffset(0x294)]
    [Source("2893250 sets bit 5 for the list it adds to; the device thread clears it in 2893400")]
    public uint PostedKinds;

    /// <summary>Kind of the device: 1 ROM, 2 HDD, 3 MU, 4 HOST, 5 MEM; the game makes 1, 2 and 5</summary>
    [FieldOffset(0x298)]
    [Source("constructor 2895010 stores its argument and picks the name for the thread by it")]
    public int DeviceKind;

    /// <summary>Extra wait in each loop of the thread, in microseconds; rounded up to whole milliseconds, 0 for none</summary>
    [FieldOffset(0x29C)]
    [Source("thread loop 28953E0 passes it at 2895739 to 21AF500 when it is not 0, which adds 999 and divides by 1000 before the Win32 sleep")]
    public uint LoopSleep;

    /// <summary>Most bytes read at once</summary>
    [FieldOffset(0x2A0)]
    [Source("2893830 and 2893C50 limit the bytes of one read by it")]
    public uint ReadBlockSize;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0x2A4)]
    [Source("2893830 ends the loop over DecompressThreads at it")]
    public uint DecompressThreadCount;

    /// <summary>True while no more files can be opened until one is closed</summary>
    [FieldOffset(0x2A8)]
    [Source("28947C0 sets it when no more files can be opened (result F0E in the low bytes) and returns at once while it is set; 28942A0 clears it after closing files")]
    public bool IsOpenStalled;

    /// <summary>True once files were taken out of the memory cache</summary>
    [FieldOffset(0x2AB)]
    [Source("28942A0 sets it when files left the cache")]
    public bool HasReleasedCache;

    /// <summary>True while the thread of the device is to go on</summary>
    [FieldOffset(0x2AC)]
    [Source("constructor 2895010 sets it; the thread loop 28953E0 ends when it is cleared")]
    public bool IsRunning;

    /// <summary>The thread of the device</summary>
    [FieldOffset(0x2B0)]
    [Source("constructor 2895010 starts it with the name CR2.Device")]
    public DLThread Thread;
}
