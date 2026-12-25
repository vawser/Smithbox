using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4FileRepository. Holds the loaded files and has a part of them worked on in every update</summary>
[GameClass("FD4::FD4FileRepository", Vtable = 0x4234960, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct FD4FileRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("32200B0 looks a name up in it with 323A720")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>A second table of resources by name</summary>
    [FieldOffset(0xA0)]
    [Source("constructor 321F4C0 has it set up as a resource table by 323A870 with its own size")]
    public FD4ResCapHashHolder SecondResCaps;

    /// <summary>Allocator of the list of files</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 321F4C0 builds the list here; 321DD80 frees its entries through it")]
    public nint WaitingFilesAllocator;

    /// <summary>Head node of a list of files in LoadState 3</summary>
    [FieldOffset(0xD0)]
    [Source("321DD80 looks a file up in the list, finishes it with 3226800 and takes it out")]
    public nint WaitingFiles;

    /// <summary>Number of files in that list</summary>
    [FieldOffset(0xD8)]
    [Source("321DD80 lowers it for the file it takes out")]
    public ulong WaitingFileCount;

    /// <summary>Pointers to the five queues of files that are not finished</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 321F4C0 makes five queues of 50h bytes; the updates 321E800 and 321E9F0 go through them")]
    public fixed ulong WorkQueues[5];

    /// <summary>Number of updates so far</summary>
    [FieldOffset(0x130)]
    [Source("321E800 and 321E9F0 raise it at their start; constructor 321F4C0 clears it")]
    public uint UpdateCount;

    /// <summary>Timer value from which the time of an update is counted. It stays 0 in this version</summary>
    [FieldOffset(0x138)]
    [Source("inferred: 321E9F0 takes 95 percent of a thirtieth of a second, adds this and takes the timer value off to get the time that is left; only constructor 321F4C0 writes it, with 0")]
    public ulong UpdateStartTime;

    /// <summary>True to stop working on the waiting files once the time of the update is used up</summary>
    [FieldOffset(0x140)]
    [Source("321E9F0 stops the first four queues for the time only when it is set and always works the fifth off; 3220250 sets it")]
    public bool IsWorkTimeLimited;

    /// <summary>The mounted devices by the name in front of the colon of a path</summary>
    [FieldOffset(0x198)]
    [Source("constructor 321F4C0 has it set up as a resource table; 321FCB0 looks up the part of a path before the colon in it, 321DC70 adds one")]
    public FD4ResCapHashHolder MountDevices;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: returned by 321FC90; passed as xmm0 to 292A3B0; asked for through 321FC90 by 14EA410 step "CSNetworkFlowStep::STEP_OnlineMode".</summary>
    [FieldOffset(0x203)]
    public byte Unk_203;
}
