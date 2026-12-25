using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetBossStatisticsData. Saved results of the player for each target boss</summary>
[GameClass("CS::CSTargetBossStatisticsData", Vtable = 0x2BE48E0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTargetBossStatisticsData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of BossEntriesBegin</summary>
    [FieldOffset(0x10)]
    [Source("1EE310 passes it as the head of the vector; destructor 1EDF70 frees the list through it")]
    public nint BossEntriesAllocator;

    /// <summary>One entry of 12 bytes for each target boss, starting with its number</summary>
    [FieldOffset(0x18)]
    [Source("1EE310 looks for the entry of each boss number and adds the missing ones; its debug text says boss ID")]
    public nint BossEntriesBegin;

    /// <summary>End of the entries in BossEntriesBegin</summary>
    [FieldOffset(0x20)]
    [Source("1EE310 raises it by 12 for each new entry")]
    public nint BossEntriesEnd;

    /// <summary>End of the memory of BossEntriesBegin</summary>
    [FieldOffset(0x28)]
    [Source("1EE310 makes the list larger when BossEntriesEnd reaches it")]
    public nint BossEntriesCapacityEnd;
}
