using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetWanderingGhostDb. Ghosts of other players that walk by. Sekiro shows none</summary>
[GameClass("NS_SPRJ::FrpgNetWanderingGhostDb", Vtable = 0x29C27A8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct FrpgNetWanderingGhostDb
{
    [FieldOffset(0x0)]
    public FrpgNetDb Base;

    [FieldOffset(0x20)]
    [Source("first member of the list 792A20 inserts into")]
    public nint GhostsAllocator;

    /// <summary>List of the ghosts known here (FrpgNetWanderingGhostDbItem).</summary>
    [FieldOffset(0x28)]
    [Source("792A20 adds a ghost, update 792470 drops expired ones")]
    public nint GhostsHead;

    [FieldOffset(0x30)]
    [Source("update 792470 lowers it")]
    public long GhostCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 790560.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: set to the result of 790710; set to 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Upload of the player's own ghost, or null.</summary>
    [FieldOffset(0x68)]
    [Source("792D50 stores the upload of the player's own ghost here, 77AA30 cancels it")]
    public nint UploadJob;

    /// <summary>Ghost download that runs now, or null.</summary>
    [FieldOffset(0x70)]
    [Source("update 792470 starts a job here when DownloadRemaining has run out and none runs, 77AA30 cancels it")]
    public nint DownloadJob;

    /// <summary>Seconds until the next ghost download.</summary>
    [FieldOffset(0x78)]
    [Source("debug text of 791D10 for the seconds left until the next download, update 792470 counts it down and starts again from NetworkParam.reloadGhostIntervalTime, 792100 sets 0 in a new map")]
    public float DownloadRemaining;

    /// <summary>Map the ghosts were last asked for.</summary>
    [FieldOffset(0x7C)]
    [Source("792100 compares it with the map the player is in now")]
    public int LastMapId;

    /// <summary>How many players the own ghost can be handed to at first.</summary>
    [FieldOffset(0x80)]
    [Source("constructor 790EE0 sets 8, debug text of 791D10 for the first number of tickets, 792D50 hands it to the ghost")]
    public int OwnGhostTickets;

    /// <summary>Test switch: don't send the own ghost.</summary>
    [FieldOffset(0x84)]
    [Source("debug text of 791D10 for no sending of ghosts")]
    public bool DebugNoUpload;

    /// <summary>Test switch: don't receive ghosts.</summary>
    [FieldOffset(0x85)]
    [Source("debug text of 791D10 for no receiving of ghosts")]
    public bool DebugNoDownload;

    /// <summary>Test switch: always show the own ghost.</summary>
    [FieldOffset(0x86)]
    [Source("debug text of 791D10 for always showing the own ghost, 7920B0 returns it")]
    public bool DebugShowOwnGhost;

    /// <summary>Test switch: mark the downloaded ghosts.</summary>
    [FieldOffset(0x87)]
    [Source("debug text of 791D10 for showing downloaded ghosts")]
    public bool DebugShowDownloaded;

    /// <summary>Test switch: use DebugLifeTime for received ghosts.</summary>
    [FieldOffset(0x88)]
    [Source("debug text of 791D10 for replacing the lifetime of received ghosts")]
    public bool DebugOverrideLifeTime;

    /// <summary>Lifetime of received ghosts while the switch is on, in seconds.</summary>
    [FieldOffset(0x89)]
    [Source("debug text of 791D10 for that lifetime in seconds, constructor 790EE0 sets 40")]
    public byte DebugLifeTime;
}
