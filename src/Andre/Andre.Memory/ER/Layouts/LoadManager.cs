using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLCR2D::LoadManagerImpl. Loader of the game's files: spreads the load requests over its devices</summary>
[GameClass("DLCR2D::LoadManagerImpl", Vtable = 0x32A3608, Size = 0xE40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE40)]
public unsafe struct LoadManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Wakes the thread of the manager</summary>
    [FieldOffset(0x20)]
    [Source("the manager thread waits on it; posting a request sets it")]
    public DLPlainSingleSignal WakeSignal;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Lock of the table of load requests, which are found by slot number</summary>
    [FieldOffset(0xF0)]
    [Source("1A2720 and 1A2800 take it to get a free request slot, 26F6700 to give one back and raise the number of the slot")]
    public DLPlainLightMutex RequestSlotLock;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x2A8)]
    public nint DLNonCopyable;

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

    [FieldOffset(0xD2F)]
    public byte Unk_D2F;

    [FieldOffset(0xD30)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Array of the threads that decompress data, 180h bytes each</summary>
    [FieldOffset(0xD60)]
    [Source("array made at start; the devices get the same pointer")]
    public nint DecompressThreads;

    /// <summary>Number of decompress threads</summary>
    [FieldOffset(0xD68)]
    [Source("bound of the loops over DecompressThreads")]
    public uint DecompressThreadCount;

    [FieldOffset(0xD70)]
    public ulong Unk_D70;

    [FieldOffset(0xD78)]
    public ulong Unk_D78;

    /// <summary>The thread of the manager</summary>
    [FieldOffset(0xD80)]
    [Source("started with the name CR2.Manager")]
    public DLThread Thread;

    [FieldOffset(0xE38)]
    public byte Unk_E38;
}
