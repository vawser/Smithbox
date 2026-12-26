using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPlatformNetworkManImp. State of the platform's online service</summary>
[GameClass("NS_SPRJ::CSPlatformNetworkManImp", Vtable = 0x2B889F8, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSPlatformNetworkMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 115B7F0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x48)]
    public CSPlatformNetworkMan* Unk_48;

    [FieldOffset(0x50)]
    [Source("constructor 1069B20 stores the member function the task calls")]
    public nint Task1Function;

    /// <summary>Not named yet. Seen: set to argument rcx.</summary>
    [FieldOffset(0x70)]
    public CSPlatformNetworkMan* Unk_70;

    [FieldOffset(0x78)]
    [Source("constructor 1069B20 stores the member function the task calls")]
    public nint Task2Function;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    [Source("first member of the vector at C8, constructor 1069B20 reserves 10 entries")]
    public nint CheckJobsAllocator;

    /// <summary>Checks of the online service subscription that run now.</summary>
    [FieldOffset(0xC8)]
    [Source("106A570 counts down the time of each entry")]
    public nint CheckJobsBegin;

    [FieldOffset(0xD0)]
    [Source("end of the same vector")]
    public nint CheckJobsEnd;

    [FieldOffset(0xD8)]
    [Source("vector end of storage")]
    public nint CheckJobsCapacityEnd;

    /// <summary>Not 0 when the subscription has to be checked again.</summary>
    [FieldOffset(0xE0)]
    [Source("106CF60 sets 1, CSPSPlusCheckStep STEP_WaitRecheckEvent 106C820 checks again when it isn't 0 and clears it")]
    public int HasRecheckEvent;

    /// <summary>Updates left in which the system still counts as suspended.</summary>
    [FieldOffset(0xE4)]
    [Source("106A360 sets 5 when a suspension was seen and answers \"suspended\" while it is above 0, 106A570 lowers it")]
    public int SuspendUpdates;

    /// <summary>Bit 0: IsMultiplayReported. Real-time multiplayer was reported as in use this frame (106A3A0 sets it each frame of TestNetStep, 106A570 clears it each update)</summary>
    [FieldOffset(0xE9)]
    public byte Flags_E9;
    public readonly bool IsMultiplayReported => (Flags_E9 >> 0 & 1) != 0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEA)]
    public byte Unk_EA;

    [FieldOffset(0xF0)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
