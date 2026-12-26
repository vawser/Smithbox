using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetBloodStainDb. Bloodstains: the ones known here, the player's own and the death replays asked for. Sekiro leaves none</summary>
[GameClass("NS_SPRJ::FrpgNetBloodStainDb", Vtable = 0x29B04C8, Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct FrpgNetBloodStainDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 76ABA0 inserts into")]
    public nint BloodStainsAllocator;

    /// <summary>List of all bloodstains known here (FrpgNetBloodStainDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("76ABA0 adds each bloodstain once by its ID")]
    public nint BloodStainsHead;

    [FieldOffset(0x30)]
    [Source("update 76A010 compares it with MaxBloodStains")]
    public long BloodStainCount;

    [FieldOffset(0x38)]
    [Source("update 76A010 compares the count with it and then drops the ones farthest from the player, constructor 768E00 sets 32")]
    public int MaxBloodStains;

    [FieldOffset(0x40)]
    [Source("first member of the list at 48, constructor 768E00")]
    public nint OwnBloodStainsAllocator;

    /// <summary>List of the player's own bloodstains.</summary>
    [FieldOffset(0x48)]
    [Source("update 76A010 looks at its last entry, clean-up 76AE20 empties it")]
    public nint OwnBloodStainsHead;

    [FieldOffset(0x50)]
    [Source("update 76A010 lowers it, clean-up 76AE20 empties the list until it is 0")]
    public long OwnBloodStainCount;

    [FieldOffset(0x58)]
    [Source("first member of the list at 60, constructor 768E00")]
    public nint RemovedOwnBloodStainsAllocator;

    /// <summary>List of own bloodstains that wait to be freed.</summary>
    [FieldOffset(0x60)]
    [Source("update 76A010 frees the entries")]
    public nint RemovedOwnBloodStainsHead;

    [FieldOffset(0x68)]
    [Source("update 76A010 empties the list until it is 0")]
    public long RemovedOwnBloodStainCount;

    [FieldOffset(0x78)]
    [Source("first member of the list 76B670 frees nodes to")]
    public nint ReplaysAllocator;

    /// <summary>List of the death replays asked for, waiting or playing.</summary>
    [FieldOffset(0x80)]
    [Source("769AE0 hands out the next waiting replay and marks it as started, 76B670 takes finished ones out")]
    public nint ReplaysHead;

    [FieldOffset(0x88)]
    [Source("76B670 lowers it")]
    public long ReplayCount;

    /// <summary>Function that makes the regular bloodstain download job.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 768E00 stores it with the timer, 76BAC0 lets E9C6A0 call it when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between bloodstain downloads.</summary>
    [FieldOffset(0xD0)]
    [Source("769D80 sets it to NetworkParam.downloadSpan_1, 769D10 to reloadSignIntervalTime_1")]
    public float DownloadInterval;

    /// <summary>Seconds until the next bloodstain download.</summary>
    [FieldOffset(0xD4)]
    [Source("the timer code E9C6A0 counts it down for 76BAC0")]
    public float DownloadRemaining;

    /// <summary>Download that runs now, or null.</summary>
    [FieldOffset(0xE0)]
    [Source("76BAC0 starts the jobs of the queue behind it here, 77A820 cancels it")]
    public nint DownloadJob;

    [FieldOffset(0xE8)]
    [Source("first member of the job queue counted at 110, 76B8F0 adds a replay download to it")]
    public nint DownloadQueueAllocator;

    [FieldOffset(0xF0)]
    [Source("second member of the same queue (DDDE60)")]
    public nint DownloadQueueProxy;

    /// <summary>Downloads that wait.</summary>
    [FieldOffset(0x110)]
    [Source("76BAC0 starts the next one when it isn't 0, 77A820 empties the queue")]
    public long DownloadQueuedJobs;
}
