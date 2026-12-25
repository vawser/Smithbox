using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPlatformNetworkManImp</summary>
[GameClass("CS::CSPlatformNetworkManImp", Vtable = 0x3ADE908, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x48)]
    public CSPlatformNetworkMan* Unk_48;

    /// <summary>Function the first task calls.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 1510E00 stores 1512110, which does nothing")]
    public nint Task1Function;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x70)]
    public CSPlatformNetworkMan* Unk_70;

    /// <summary>Function the second task calls.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 1510E00 stores 1511F40")]
    public nint Task2Function;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    [Source("first member of the vector at C8, 10 entries are reserved")]
    public nint CheckJobsAllocator;

    /// <summary>Checks of the online service subscription that run now.</summary>
    [FieldOffset(0xC8)]
    [Source("1511720 takes a finished job out, task 1511F40 counts down the time of each")]
    public nint CheckJobsBegin;

    [FieldOffset(0xD0)]
    [Source("end of the same vector")]
    public nint CheckJobsEnd;

    /// <summary>End of the memory made for the checks.</summary>
    [FieldOffset(0xD8)]
    [Source("constructor 1510E00 measures the reserved memory with it")]
    public nint CheckJobsCapacityEnd;

    /// <summary>Not 0 when the subscription has to be checked again.</summary>
    [FieldOffset(0xE0)]
    [Source("CSPSPlusCheckStep STEP_WaitRecheckEvent 1513C10 checks again when it isn't 0 and clears it")]
    public int HasRecheckEvent;

    /// <summary>Updates left in which the platform's event still counts as recent.</summary>
    [FieldOffset(0xE4)]
    [Source("15119B0 sets 5 when the byte at EA is set and answers yes while it is above 0, task 1511F40 lowers it by one")]
    public int RecentCheckUpdates;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;
}
