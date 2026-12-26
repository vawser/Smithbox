using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetBloodMessageDb. Player messages: the ones known here, the player's own and the recently read ones</summary>
[GameClass("NS_SPRJ::FrpgNetBloodMessageDb", Vtable = 0x29AEE70, Size = 0x1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B0)]
public unsafe struct FrpgNetBloodMessageDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 761C30 inserts into")]
    public nint MessagesAllocator;

    /// <summary>List of all messages known here (FrpgNetBloodMessageDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("761C30 adds each message once by its ID, 760020 frees expired ones")]
    public nint MessagesHead;

    [FieldOffset(0x30)]
    [Source("760020 compares it with MaxMessages")]
    public long MessageCount;

    [FieldOffset(0x38)]
    [Source("760020 drops the oldest messages of others above it, 75F500 loads at most this many from the save, constructor 75CE60 sets 128")]
    public int MaxMessages;

    [FieldOffset(0x40)]
    [Source("first member of the list 75F500 adds the save's own messages to")]
    public nint OwnMessagesAllocator;

    /// <summary>List of messages the player wrote.</summary>
    [FieldOffset(0x48)]
    [Source("763990 and 763AC0 take messages out, 760020 refreshes them")]
    public nint OwnMessagesHead;

    [FieldOffset(0x50)]
    [Source("763990 compares it with MaxOwnMessages")]
    public long OwnMessageCount;

    [FieldOffset(0x58)]
    [Source("first member of the list 763AC0 moves messages to")]
    public nint RemovedOwnMessagesAllocator;

    /// <summary>List of own messages that were erased and wait to be freed.</summary>
    [FieldOffset(0x60)]
    [Source("763AC0 moves erased own messages here, 760020 frees them")]
    public nint RemovedOwnMessagesHead;

    [FieldOffset(0x68)]
    [Source("763AC0 raises it, 760020 empties the list until it is 0")]
    public long RemovedOwnMessageCount;

    /// <summary>Protected messages are limited by it too.</summary>
    [FieldOffset(0x70)]
    [Source("763990 makes room when the own list reaches it, constructor 75CE60 sets 10")]
    public int MaxOwnMessages;

    /// <summary>Draws the messages in the world.</summary>
    [FieldOffset(0x78)]
    [Source("764050 creates it with 0, 7636F0 passes new messages to it")]
    public BloodMessageInsMan* MessageInsMan;

    /// <summary>The other of the two managers.</summary>
    [FieldOffset(0x80)]
    [Source("764050 creates it with 1, every message change goes to both managers")]
    public BloodMessageInsMan* SecondMessageInsMan;

    [FieldOffset(0x88)]
    [Source("first member of the list 7616B0 adds to")]
    public nint RecentMessagesAllocator;

    /// <summary>List of recently read messages, newest first; written to the save.</summary>
    [FieldOffset(0x90)]
    [Source("7616B0 moves a message to the front when the player reads it, rating 760AC0 searches it")]
    public nint RecentMessagesHead;

    [FieldOffset(0x98)]
    [Source("7616B0 compares it with MaxRecentMessages")]
    public long RecentMessageCount;

    [FieldOffset(0xA0)]
    [Source("7616B0 drops the last one above it, constructor 75CE60 sets 10")]
    public int MaxRecentMessages;

    /// <summary>Function that makes the regular message download job.</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 75CE60 stores it with the timer, 764740 lets E9C6A0 call it when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between message downloads.</summary>
    [FieldOffset(0xE8)]
    [Source("75F1A0 sets it to NetworkParam.downloadSpan_0, 764050 to reloadSignIntervalTime_0")]
    public float DownloadInterval;

    /// <summary>Seconds until the next message download.</summary>
    [FieldOffset(0xEC)]
    [Source("the timer code E9C6A0 counts it down for 764740")]
    public float DownloadRemaining;

    /// <summary>Message download that runs now, or null.</summary>
    [FieldOffset(0xF0)]
    [Source("764740 lets the timer queue jobs at F8 and starts them here, 77A590 cancels it")]
    public nint DownloadJob;

    [FieldOffset(0xF8)]
    [Source("first member of the job queue counted at 120")]
    public nint DownloadQueueAllocator;

    [FieldOffset(0x100)]
    [Source("second member of the same queue (DDDE60)")]
    public nint DownloadQueueProxy;

    /// <summary>Message downloads that wait.</summary>
    [FieldOffset(0x120)]
    [Source("764740 starts the next one when it isn't 0, 77A590 empties the queue")]
    public long DownloadQueuedJobs;

    /// <summary>Job for one of the player's own messages that runs now, or null.</summary>
    [FieldOffset(0x128)]
    [Source("update 760020 starts the jobs of the queue behind it here, 77A590 cancels it")]
    public nint OwnMessageJob;

    [FieldOffset(0x130)]
    [Source("7636F0 and 763AC0 add the jobs for own messages to this queue")]
    public nint OwnMessageQueueAllocator;

    [FieldOffset(0x138)]
    [Source("second member of the same queue (DDDE60)")]
    public nint OwnMessageQueueProxy;

    /// <summary>Jobs for own messages that wait.</summary>
    [FieldOffset(0x158)]
    [Source("77A590 empties the queue until it is 0")]
    public long OwnMessageQueuedJobs;

    /// <summary>Rating that is being sent, or null.</summary>
    [FieldOffset(0x160)]
    [Source("760AC0 stores the rating request here, 77A590 cancels it")]
    public nint RatingJob;

    [FieldOffset(0x168)]
    [Source("763120 adds a job for the message with the given ID (767800)")]
    public nint GhostDownloadQueueAllocator;

    [FieldOffset(0x170)]
    [Source("second member of the same queue (DDDE60)")]
    public nint GhostDownloadQueueProxy;

    /// <summary>Ghost downloads that wait.</summary>
    [FieldOffset(0x190)]
    [Source("77A590 empties the queue until it is 0")]
    public long GhostDownloadQueuedJobs;

    /// <summary>Download of the ghost that belongs to a message, or null while none runs.</summary>
    [FieldOffset(0x198)]
    [Source("update 760020 starts the jobs of the queue before it here; 763120 fills that queue through 767800 and E94440, which makes a CSBloodMessageGhostDownloadJob; 77A590 cancels it")]
    public nint GhostDownloadJob;

    /// <summary>Online play worked at the last update.</summary>
    [FieldOffset(0x1A0)]
    [Source("update 760020 compares it with whether online play works now and clears the messages (75E090) when that has ended")]
    public bool WasOnline;

    /// <summary>Message slot chosen in the debug menu.</summary>
    [FieldOffset(0x1A1)]
    [Source("debug text of 7628E0 for the menu slot ID")]
    public byte DebugMenuSlot;
}
