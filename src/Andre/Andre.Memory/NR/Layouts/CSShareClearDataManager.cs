using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x58. It has no vtable, so the game doesn't tell its name. Clear data shared between players: uploading the own data and downloading that of others</summary>
[GameClass("CS::CSNetManImp+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSShareClearDataManager
{
    [FieldOffset(0x0)]
    [Source("first member of the job queue counted at 28")]
    public nint UploadQueueAllocator;

    [FieldOffset(0x8)]
    [Source("second member of the same queue (80CAD0)")]
    public nint UploadQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x10)]
    [Source("80C9D0 finds the first job through it")]
    public nint UploadQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x18)]
    [Source("80C9D0 wraps the position with it")]
    public ulong UploadQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x20)]
    [Source("80C9D0 reads the first job at it")]
    public ulong UploadQueueStart;

    /// <summary>Uploads waiting.</summary>
    [FieldOffset(0x28)]
    [Source("B71840, which sends the player's clear data, adds its job to this queue (B71D7A), update B71550 starts the next one when it isn't 0")]
    public long QueuedUploadJobs;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    /// <summary>Upload that runs now, or null.</summary>
    [FieldOffset(0x38)]
    [Source("update B71550 moves the next job of the upload queue here")]
    public nint UploadJob;

    [FieldOffset(0x40)]
    [Source("first member of the job queue counted at 68")]
    public nint DownloadQueueAllocator;

    [FieldOffset(0x48)]
    [Source("second member of the same queue (80CAD0)")]
    public nint DownloadQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x50)]
    [Source("80C9D0 finds the first job through it")]
    public nint DownloadQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x58)]
    [Source("80C9D0 wraps the position with it")]
    public ulong DownloadQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x60)]
    [Source("80C9D0 reads the first job at it")]
    public ulong DownloadQueueStart;

    /// <summary>Jobs waiting in the second queue.</summary>
    [FieldOffset(0x68)]
    [Source("B70FB0 adds the download, update B71550 starts the next one when it isn't 0")]
    public long QueuedDownloadJobs;

    /// <summary>Download that runs now, or null.</summary>
    [FieldOffset(0x78)]
    [Source("update B71550 moves the next job of the second queue here")]
    public nint DownloadJob;

    [FieldOffset(0x80)]
    [Source("allocator of the list B70FB0 empties")]
    public nint ClearDataAllocator;

    /// <summary>List of the clear data of other players.</summary>
    [FieldOffset(0x88)]
    [Source("B70FB0 empties it and downloads it anew, B71220 finds one by its ID for the menu 8BD710")]
    public nint ClearDataHead;

    [FieldOffset(0x90)]
    [Source("count of the same list")]
    public long ClearDataCount;

    /// <summary>Unlocked mode level to use instead of the one from the event flags; -1 for none.</summary>
    [FieldOffset(0x98)]
    [Source("CalcUnlockedModeLevel B70D90 returns it unless it is negative, constructor B706A0 sets -1")]
    public int ForcedModeLevel;

    /// <summary>The same for the levels of the DLC.</summary>
    [FieldOffset(0x9C)]
    [Source("CalcDlcUnlockedModeLevel B70BB0 returns it unless it is negative, constructor B706A0 sets -1")]
    public int ForcedDlcModeLevel;

    /// <summary>Result of the last upload, 0 for success.</summary>
    [FieldOffset(0xA0)]
    [Source("CSShareClearDataUploadJob sets 0 on success (B72C60) and the error code on failure (B72CE0)")]
    public int LastUploadResult;

    /// <summary>Server ID of the clear data uploaded last.</summary>
    [FieldOffset(0xA8)]
    [Source("CSShareClearDataUploadJob stores the ID from the server's answer, 0 on failure")]
    public ulong UploadedDataId;
}
