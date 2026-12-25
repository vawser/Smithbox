using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetBloodStainDb. Bloodstains: the ones known here, the player's own and the death replays asked for</summary>
[GameClass("CS::CSNetBloodStainDb", Vtable = 0x29CF580, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct CSNetBloodStainDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1C6460 inserts into")]
    public nint BloodStainsAllocator;

    /// <summary>List of all bloodstains known here (CSNetBloodStainDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("1C6460 adds each bloodstain once by its ID")]
    public nint BloodStainsHead;

    [FieldOffset(0x18)]
    [Source("count of the same list")]
    public long BloodStainCount;

    [FieldOffset(0x20)]
    [Source("update 1C59F0 compares the count with it and then drops the ones farthest from the player, constructor sets 32")]
    public int MaxBloodStains;

    [FieldOffset(0x28)]
    [Source("first member of the list 1C7670 adds to")]
    public nint OwnBloodStainsAllocator;

    /// <summary>List of the player's own bloodstains.</summary>
    [FieldOffset(0x30)]
    [Source("1C7670 adds one when the player dies and removes the oldest when full")]
    public nint OwnBloodStainsHead;

    [FieldOffset(0x38)]
    [Source("1C7670 compares it with MaxOwnBloodStains")]
    public long OwnBloodStainCount;

    [FieldOffset(0x40)]
    [Source("first member of the list 1C7670 moves old ones to")]
    public nint RemovedOwnBloodStainsAllocator;

    /// <summary>List of own bloodstains that wait to be freed.</summary>
    [FieldOffset(0x48)]
    [Source("1C7670 moves the oldest own bloodstain here")]
    public nint RemovedOwnBloodStainsHead;

    [FieldOffset(0x50)]
    [Source("1C7670 raises it")]
    public long RemovedOwnBloodStainCount;

    [FieldOffset(0x58)]
    [Source("1C7670 compares the own count with it, constructor sets 10")]
    public ushort MaxOwnBloodStains;

    [FieldOffset(0x60)]
    [Source("first member of the list 1C7150 frees nodes to")]
    public nint ReplaysAllocator;

    /// <summary>List of the death replays asked for, waiting or playing.</summary>
    [FieldOffset(0x68)]
    [Source("1C5450 hands out the next waiting replay and marks it as started, 1C7150 takes finished ones out for the replay code 6EE660")]
    public nint ReplaysHead;

    [FieldOffset(0x70)]
    [Source("1C7150 lowers it")]
    public long ReplayCount;

    /// <summary>Function that makes the regular download job.</summary>
    [FieldOffset(0xB0)]
    [Source("constructor 1C4890 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between bloodstain downloads.</summary>
    [FieldOffset(0xB8)]
    [Source("1C5680 sets it from NetworkParam.bloodStainDownloadTime")]
    public float DownloadInterval;

    /// <summary>Seconds until the next download.</summary>
    [FieldOffset(0xBC)]
    [Source("part of the timer 1C5680 sets up")]
    public float DownloadRemaining;

    /// <summary>Upload of the player's own bloodstain, or null.</summary>
    [FieldOffset(0xC0)]
    [Source("1C7670 stores the upload of the new bloodstain here, 1CBCD0 cancels it")]
    public nint UploadJob;

    /// <summary>Download that runs now, or null.</summary>
    [FieldOffset(0xC8)]
    [Source("1C7870 lets the download timer queue jobs at D0 and starts them here, 1CBCD0 cancels it")]
    public nint DownloadJob;

    [FieldOffset(0xD0)]
    [Source("first member of the job queue counted at F8")]
    public nint DownloadQueueAllocator;

    [FieldOffset(0xD8)]
    [Source("second member of the same queue (7A9A00)")]
    public nint DownloadQueueProxy;

    /// <summary>Downloads waiting.</summary>
    [FieldOffset(0xF8)]
    [Source("1CBCD0 empties the queue until this is 0")]
    public long QueuedDownloadJobs;
}
