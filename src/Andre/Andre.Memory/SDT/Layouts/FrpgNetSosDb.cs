using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetSosDb. Summon signs: the ones downloaded and the ones the player placed. Players can't summon each other in Sekiro</summary>
[GameClass("NS_SPRJ::FrpgNetSosDb", Vtable = 0x29C14B0, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct FrpgNetSosDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 78A410 inserts into")]
    public nint SignsAllocator;

    /// <summary>List of the signs known here (FrpgNetSosDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("78A410 adds a sign or refreshes the one with the same ID, update 789510 drops expired ones")]
    public nint SignsHead;

    [FieldOffset(0x30)]
    [Source("update 789510 lowers it when a sign goes")]
    public long SignCount;

    /// <summary>The step that manages the connections to other players, null while it doesn't run.</summary>
    [FieldOffset(0x38)]
    [Source("FrpgNetConnectManStep stores itself here at its start (772390) and clears it at its end, update 789510 drops requests and withdraws the own signs while it is 0")]
    public FrpgNetConnectManStep* ConnectManStep;

    [FieldOffset(0x40)]
    [Source("first member of the list at 48, constructor 787F40")]
    public nint OwnSignsAllocator;

    /// <summary>List of the signs the player has placed.</summary>
    [FieldOffset(0x48)]
    [Source("7893B0 searches it by sign ID, 78B0F0 takes signs out")]
    public nint OwnSignsHead;

    [FieldOffset(0x50)]
    [Source("789380 tests it for whether the player has a sign out")]
    public long OwnSignCount;

    [FieldOffset(0x58)]
    [Source("first member of the list at 60, constructor 787F40")]
    public nint RemovedOwnSignsAllocator;

    /// <summary>List of own signs that were withdrawn and wait to be freed.</summary>
    [FieldOffset(0x60)]
    [Source("78B0F0 moves withdrawn signs here, update 789510 frees them")]
    public nint RemovedOwnSignsHead;

    [FieldOffset(0x68)]
    [Source("78B0F0 raises it, update 789510 empties the list until it is 0")]
    public long RemovedOwnSignCount;

    /// <summary>Seconds between refreshes of the player's own sign.</summary>
    [FieldOffset(0x70)]
    [Source("constructor 787F40 sets 10, debug text of 788F00 for the update interval of the own sign")]
    public float OwnSignRefreshTime;

    /// <summary>Seconds. Each refresh gives the sign this much again.</summary>
    [FieldOffset(0x74)]
    [Source("constructor 787F40 sets 30, debug text of 788F00 for the first lifetime of the own sign")]
    public float OwnSignLifeTime;

    /// <summary>How many players the sign can be handed to at first.</summary>
    [FieldOffset(0x78)]
    [Source("constructor 787F40 sets 12, debug text of 788F00 for the first number of tickets, update 789510 hands it to the sign")]
    public int OwnSignTickets;

    /// <summary>Kind of the player's own sign that is being kept up, 21 for none.</summary>
    [FieldOffset(0x7C)]
    [Source("78B010 passes it to 78B0F0, which withdraws the own signs of that type; reset 788D20 sets 15h")]
    public int OwnSignType;

    /// <summary>Not named yet. Seen: compared with NS_SPRJ::FrpgNetSosDb+260; address passed as r8 to 78B010; set to 0.</summary>
    [FieldOffset(0x260)]
    public uint Unk_260;

    /// <summary>Server ID of that sign, 0 for none.</summary>
    [FieldOffset(0x268)]
    [Source("78B0F0 compares it with the sign's ID and clears it when that sign is withdrawn, 7894C0 clears it after joining")]
    public ulong OwnSignId;

    [FieldOffset(0x270)]
    [Source("first member of the list at 278, constructor 787F40")]
    public nint SummonRequestsAllocator;

    /// <summary>List of signs of other players that are about to be summoned, with the state of each request.</summary>
    [FieldOffset(0x278)]
    [Source("update 789510 adds one for a sign, 7892C0 takes the next one that waits, 78AC60 frees finished ones")]
    public nint SummonRequestsHead;

    [FieldOffset(0x280)]
    [Source("update 789510 keeps the list below 32 entries")]
    public long SummonRequestCount;

    [FieldOffset(0x288)]
    [Source("first member of the list 78B2A0 adds to")]
    public nint ReservedSummonsAllocator;

    /// <summary>List of summons that still have to be asked for.</summary>
    [FieldOffset(0x290)]
    [Source("78B2A0 adds an entry for an ID from SosSignMan, 789320 searches it, update 789510 sends the requests")]
    public nint ReservedSummonsHead;

    [FieldOffset(0x298)]
    [Source("78B2A0 raises it, update 789510 lowers it")]
    public long ReservedSummonCount;

    /// <summary>Sign creation that runs now, or null.</summary>
    [FieldOffset(0x2A0)]
    [Source("update 789510 starts the jobs of the queue behind it here, 789360 tells the item code 8522B0 that it runs")]
    public nint CreateSignJob;

    [FieldOffset(0x2A8)]
    [Source("first member of the job queue counted at 2D0, 78A910 adds to it")]
    public nint CreateSignQueueAllocator;

    [FieldOffset(0x2B0)]
    [Source("second member of the same queue (DDDE60)")]
    public nint CreateSignQueueProxy;

    /// <summary>Sign creations that wait.</summary>
    [FieldOffset(0x2D0)]
    [Source("update 789510 starts the next job when it isn't 0")]
    public long CreateSignQueuedJobs;

    /// <summary>Other sign job that runs now, such as a download or a refresh, or null.</summary>
    [FieldOffset(0x2D8)]
    [Source("cancelled by 77A950, takes the jobs of the queue behind it")]
    public nint SignJob;

    [FieldOffset(0x2E0)]
    [Source("first member of the job queue counted at 308, 78B010 and 78B0F0 add to it")]
    public nint SignQueueAllocator;

    [FieldOffset(0x2E8)]
    [Source("second member of the same queue (DDDE60)")]
    public nint SignQueueProxy;

    /// <summary>Sign jobs that wait.</summary>
    [FieldOffset(0x308)]
    [Source("77A950 empties the queue until this is 0")]
    public long SignQueuedJobs;

    /// <summary>Function that makes the regular sign download job.</summary>
    [FieldOffset(0x348)]
    [Source("constructor 787F40 stores it with the timer, E9C6A0 lets it make the next job when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between sign downloads.</summary>
    [FieldOffset(0x350)]
    [Source("7893F0 sets it to NetworkParam.signDownloadSpan, E9C6A0 starts the timer with it")]
    public float DownloadInterval;

    /// <summary>Seconds until the next sign download.</summary>
    [FieldOffset(0x354)]
    [Source("E9C6A0 counts it down, 788E00 sets 0 to download at once")]
    public float DownloadRemaining;

    /// <summary>Function that makes the regular update job of the player's own sign.</summary>
    [FieldOffset(0x390)]
    [Source("constructor 787F40 stores it with the timer, E9C6A0 lets it make the next job when the time is up")]
    public nint UpdateCallback;

    /// <summary>Seconds between updates of the own sign on the server.</summary>
    [FieldOffset(0x398)]
    [Source("7893F0 sets it to NetworkParam.signUpdateSpan, E9C6A0 starts the timer with it")]
    public float UpdateInterval;

    /// <summary>Seconds until the next update of the own sign.</summary>
    [FieldOffset(0x39C)]
    [Source("E9C6A0 counts it down, 788E10 sets 0 to update at once")]
    public float UpdateRemaining;
}
