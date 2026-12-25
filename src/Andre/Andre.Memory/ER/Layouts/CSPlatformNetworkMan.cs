using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlatformNetworkManImp</summary>
[GameClass("CS::CSPlatformNetworkManImp", Vtable = 0x2BA2FA8, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to E1D770.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x48)]
    public CSPlatformNetworkMan* Unk_48;

    [FieldOffset(0x50)]
    [Source("constructor CC4BA0 stores the member function the task calls")]
    public nint Task1Function;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x70)]
    public CSPlatformNetworkMan* Unk_70;

    [FieldOffset(0x78)]
    [Source("constructor CC4BA0 stores the member function the task calls")]
    public nint Task2Function;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    [Source("first member of the vector at C8, 10 entries are reserved")]
    public nint CheckJobsAllocator;

    /// <summary>Checks of the online service subscription that run now.</summary>
    [FieldOffset(0xC8)]
    [Source("CSPSPlusCheckStep CC6F00 takes a finished check out through CC51F0, the task CC5650 counts the time of each down and ends it at 0")]
    public nint CheckJobsBegin;

    [FieldOffset(0xD0)]
    [Source("end of the same vector")]
    public nint CheckJobsEnd;

    [FieldOffset(0xD8)]
    [Source("vector end of storage")]
    public nint CheckJobsCapacityEnd;

    /// <summary>Not 0 when the subscription has to be checked again.</summary>
    [FieldOffset(0xE0)]
    [Source("CSPSPlusCheckStep STEP_WaitRecheckEvent CC7000 checks again when it isn't 0 and clears it")]
    public int HasRecheckEvent;

    /// <summary>Updates left in which CC5410 still says yes after its event.</summary>
    [FieldOffset(0xE4)]
    [Source("CC5410 sets 5, the task CC5650 lowers it by one down to 0")]
    public int RecentCheckUpdates;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xF0)]
    public nint FD4TimeTemplate_float;
}
