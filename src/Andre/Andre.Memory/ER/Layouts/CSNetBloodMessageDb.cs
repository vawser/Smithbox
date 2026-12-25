using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetBloodMessageDb. Player messages: the ones known here, the player's own and the recently read ones</summary>
[GameClass("CS::CSNetBloodMessageDb", Vtable = 0x29CEC68, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSNetBloodMessageDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1BFFC0 inserts into")]
    public nint MessagesAllocator;

    /// <summary>List of all messages known here (CSNetBloodMessageDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("1BFFC0 adds each message once by its ID, 1BE980 frees expired ones")]
    public nint MessagesHead;

    [FieldOffset(0x18)]
    [Source("1BFFC0 raises it")]
    public long MessageCount;

    [FieldOffset(0x20)]
    [Source("1BE980 drops the oldest messages of others above it, 1BDB30 loads at most this many from the save, constructor sets 128")]
    public int MaxMessages;

    [FieldOffset(0x28)]
    [Source("first member of the list 1BDB30 adds the save's own messages to")]
    public nint OwnMessagesAllocator;

    /// <summary>List of messages the player wrote.</summary>
    [FieldOffset(0x30)]
    [Source("1C13B0 removes the oldest unprotected one when it is full, the protect menu 1BFE60 searches it")]
    public nint OwnMessagesHead;

    [FieldOffset(0x38)]
    [Source("1C13B0 compares it with MaxOwnMessages")]
    public long OwnMessageCount;

    [FieldOffset(0x40)]
    [Source("first member of the list 1C14E0 moves messages to")]
    public nint RemovedOwnMessagesAllocator;

    /// <summary>List of own messages that were erased and wait to be freed.</summary>
    [FieldOffset(0x48)]
    [Source("1C14E0 moves erased own messages here, 1BE980 frees them")]
    public nint RemovedOwnMessagesHead;

    [FieldOffset(0x50)]
    [Source("1C14E0 raises it, 1BE980 empties the list until it is 0")]
    public long RemovedOwnMessageCount;

    /// <summary>Protected messages are limited by it too.</summary>
    [FieldOffset(0x58)]
    [Source("1C13B0 makes room when the own list reaches it, constructor sets 10")]
    public int MaxOwnMessages;

    /// <summary>Draws the messages in the world.</summary>
    [FieldOffset(0x60)]
    [Source("1C19F0 creates it with 0, 1BF020 passes rated messages to it")]
    public BloodMessageInsMan* MessageInsMan;

    /// <summary>The other of the two managers.</summary>
    [FieldOffset(0x68)]
    [Source("1C19F0 creates it with 1, every message change goes to both managers")]
    public BloodMessageInsMan* SecondMessageInsMan;

    [FieldOffset(0x70)]
    [Source("first member of the list 1BFB90 adds to")]
    public nint RecentMessagesAllocator;

    /// <summary>List of recently read messages, newest first; written to the save.</summary>
    [FieldOffset(0x78)]
    [Source("1BFB90 moves a message to the front when the player reads it, rating 1BF020 searches it")]
    public nint RecentMessagesHead;

    [FieldOffset(0x80)]
    [Source("1BFB90 compares it with MaxRecentMessages")]
    public long RecentMessageCount;

    [FieldOffset(0x88)]
    [Source("1BFB90 drops the last one above it, constructor sets 10")]
    public int MaxRecentMessages;

    /// <summary>Function that makes the regular download job.</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 1BC030 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between message downloads.</summary>
    [FieldOffset(0xD0)]
    [Source("1BD9C0 sets it from NetworkParam.bloodMessageDownloadTime")]
    public float DownloadInterval;

    /// <summary>Seconds until the next download.</summary>
    [FieldOffset(0xD4)]
    [Source("part of the timer 1BD9C0 sets up")]
    public float DownloadRemaining;

    /// <summary>Message download that runs now, or null.</summary>
    [FieldOffset(0xD8)]
    [Source("1C1F40 lets the download timer queue jobs at E0 and starts them here, 1CBAF0 cancels it")]
    public nint DownloadJob;

    [FieldOffset(0xE0)]
    [Source("first member of the job queue behind DownloadJob")]
    public nint DownloadQueueAllocator;

    [FieldOffset(0xE8)]
    [Source("second member of the same queue (7A9A00)")]
    public nint DownloadQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0xF0)]
    [Source("7A9AB0 finds the first job through it")]
    public nint DownloadQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xF8)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong DownloadQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x100)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong DownloadQueueStart;

    /// <summary>Downloads waiting.</summary>
    [FieldOffset(0x108)]
    [Source("A5CD00 only adds a job when it is 0")]
    public long QueuedDownloadJobs;

    /// <summary>Job that runs now from the second queue, or null.</summary>
    [FieldOffset(0x118)]
    [Source("the queue right behind it (120) takes the jobs for own messages (1C14E0, 1C1210), 1CBAF0 cancels it")]
    public nint OwnMessageJob;

    [FieldOffset(0x120)]
    [Source("1C1210 adds the jobs for own messages to this queue")]
    public nint OwnMessageQueueAllocator;

    [FieldOffset(0x128)]
    [Source("second member of the same queue (7A9A00)")]
    public nint OwnMessageQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x130)]
    [Source("7A9AB0 finds the first job through it")]
    public nint OwnMessageQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x138)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong OwnMessageQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x140)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong OwnMessageQueueStart;

    /// <summary>Jobs for own messages waiting.</summary>
    [FieldOffset(0x148)]
    [Source("7A9B50 raises it with each job 1C1210 adds")]
    public long QueuedOwnMessageJobs;

    /// <summary>Rating that is being sent, or null.</summary>
    [FieldOffset(0x158)]
    [Source("1BF020 stores the rating request here, 1CBAF0 cancels it")]
    public nint RatingJob;
}
