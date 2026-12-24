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

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Array of the threads that decompress data</summary>
    [FieldOffset(0x60)]
    [Source("start and post loops step through it by 180h")]
    public nint DecompressThreads;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>The load request the device is reading</summary>
    [FieldOffset(0x80)]
    [Source("set to the load request being read")]
    public nint CurrentRequest;

    [FieldOffset(0x88)]
    public ulong Unk_88;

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

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Number of requests in the open queue</summary>
    [FieldOffset(0x110)]
    [Source("raised and lowered with the open queue")]
    public ulong OpenQueueCount;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Number of requests in the load queue</summary>
    [FieldOffset(0x148)]
    [Source("26F31B0 clears it with the list at 138; raised and lowered with the load queue")]
    public ulong LoadQueueCount;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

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

    [FieldOffset(0x2A9)]
    public byte Unk_2A9;

    [FieldOffset(0x2AA)]
    public byte Unk_2AA;

    [FieldOffset(0x2AB)]
    public byte Unk_2AB;

    /// <summary>True while the thread of the device is to go on</summary>
    [FieldOffset(0x2AC)]
    [Source("the thread loop ends when it is cleared")]
    public bool IsRunning;

    /// <summary>The thread of the device</summary>
    [FieldOffset(0x2B0)]
    [Source("started with the name CR2.Device")]
    public DLThread Thread;
}
