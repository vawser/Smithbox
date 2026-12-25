using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlatformNetworkManImp</summary>
[GameClass("CS::CSPlatformNetworkManImp", Vtable = 0x2CA4050, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to F61390.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x50)]
    [Source("constructor E08850 stores the member function the task calls")]
    public nint Task1Function;

    [FieldOffset(0x78)]
    [Source("constructor E08850 stores the member function the task calls")]
    public nint Task2Function;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    [Source("first member of the vector at C8, 10 entries are reserved")]
    public nint CheckJobsAllocator;

    /// <summary>Checks of the online service subscription that run now.</summary>
    [FieldOffset(0xC8)]
    [Source("E0AFB0 takes a finished check out through E08E20")]
    public nint CheckJobsBegin;

    [FieldOffset(0xD0)]
    [Source("end of the same vector")]
    public nint CheckJobsEnd;

    [FieldOffset(0xD8)]
    [Source("vector end of storage")]
    public nint CheckJobsCapacityEnd;

    /// <summary>Not 0 when the subscription has to be checked again.</summary>
    [FieldOffset(0xE0)]
    [Source("the waiting step E0B0B0 goes on when it isn't 0 and clears it")]
    public int HasRecheckEvent;

    /// <summary>Updates left in which E090E0 still says yes after its event.</summary>
    [FieldOffset(0xE4)]
    [Source("E090E0 sets 5 after its event and says yes; the task E093E0 counts it down to 0")]
    public int RecentCheckUpdates;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xF0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
