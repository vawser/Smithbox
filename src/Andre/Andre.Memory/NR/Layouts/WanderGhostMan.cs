using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WanderGhostManImp. Its size isn't known: the struct ends at the last field found. Other players' wandering ghosts: sending the own recording and showing those of others.</summary>
[GameClass("CS::WanderGhostManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x112)]
public unsafe struct WanderGhostMan
{
    [FieldOffset(0x0)]
    [Source("first member of the vector at 8")]
    public nint ReplaysAllocator;

    /// <summary>Numbers of the ghosts to play.</summary>
    [FieldOffset(0x8)]
    [Source("inferred: update 7452A0 passes each 4-byte entry to 746430, which plays ghosts")]
    public nint ReplaysBegin;

    [FieldOffset(0x10)]
    [Source("end of the vector that starts at ReplaysBegin")]
    public nint ReplaysEnd;

    [FieldOffset(0x18)]
    [Source("vector end of storage")]
    public nint ReplaysCapacityEnd;

    /// <summary>Seconds until the own ghost recording is handled again.</summary>
    [FieldOffset(0x38)]
    [Source("7452A0 sets it from NetworkParam.updateWanderGhostIntervalTime, counts it down and calls 745ED0, which prepares the own recording")]
    public float UploadTimer;

    /// <summary>1 while other players' ghosts are left out, in multiplayer or with too many characters.</summary>
    [FieldOffset(0x3C)]
    [Source("update 7452A0 sets 1 once it has removed the ghosts because 73C590 said yes: a session runs or there are more than 8 characters; 0 when that is over")]
    public int HasRemovedGhosts;

    [FieldOffset(0x40)]
    public FD4StepBase_WanderGhostDrawSwitcher FD4StepBase_WanderGhostDrawSwitcher;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Test switch: sends the own ghost more often and writes the recording out.</summary>
    [FieldOffset(0x110)]
    [Source("inferred: 745270 returns it; UploadTimer takes the short time 73B3A0 with it; nothing sets it")]
    public bool IsFrequentUploadA;

    /// <summary>Test switch: sends the own ghost more often.</summary>
    [FieldOffset(0x111)]
    [Source("inferred: 745280 returns it; UploadTimer takes the short time 73B3A0 with it; nothing sets it")]
    public bool IsFrequentUploadB;
}
