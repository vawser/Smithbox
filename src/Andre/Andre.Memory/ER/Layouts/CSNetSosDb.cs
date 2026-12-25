using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetSosDb. Summon signs: the ones downloaded, the ones the player placed, the ones shown nearby and the summoning pools</summary>
[GameClass("CS::CSNetSosDb", Vtable = 0x29D1480, Size = 0x680)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x680)]
public unsafe struct CSNetSosDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1D6140 inserts into")]
    public nint SignsAllocator;

    /// <summary>List of the signs known here (CSNetSosDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("download jobs 1D5290 and 1D5660 add to it, 1D3B60 walks it")]
    public nint SignsHead;

    [FieldOffset(0x18)]
    [Source("1D6140 raises it")]
    public long SignCount;

    [FieldOffset(0x20)]
    [Source("first member of the list 1D70A0 adds to")]
    public nint OwnSignsAllocator;

    /// <summary>List of the signs the player has placed.</summary>
    [FieldOffset(0x28)]
    [Source("the sign creation jobs add to it (1D9030, 1D9130), 1D8A30 takes signs out")]
    public nint OwnSignsHead;

    [FieldOffset(0x30)]
    [Source("1D9030 and 1D9130 raise it, 1D3000 checks it")]
    public long OwnSignCount;

    [FieldOffset(0x38)]
    [Source("first member of the list 1D8A30 moves withdrawn signs to")]
    public nint RemovedOwnSignsAllocator;

    /// <summary>List of own signs that were withdrawn and wait to be freed.</summary>
    [FieldOffset(0x40)]
    [Source("1D8A30 moves withdrawn signs here, 1D3B60 frees them")]
    public nint RemovedOwnSignsHead;

    [FieldOffset(0x48)]
    [Source("1D8A30 raises it, 1D3B60 empties the list until it is 0")]
    public long RemovedOwnSignCount;

    /// <summary>Seconds between refreshes of the player's own sign, 10.</summary>
    [FieldOffset(0x50)]
    [Source("1D70A0 copies it to each new own sign, 1D3B60 counts that down")]
    public float OwnSignRefreshTime;

    /// <summary>Seconds, 30. Each refresh gives the sign this much again.</summary>
    [FieldOffset(0x54)]
    [Source("1D70A0 passes it to the new sign item as its remaining time")]
    public float OwnSignLifeTime;

    /// <summary>Multiplay type of the player's own sign; first byte of the copied sign info.</summary>
    [FieldOffset(0x5C)]
    [Source("1D9030 copies the sign info here, 1D8550 and 1D8A30 read its first byte as the type")]
    public byte OwnSignMultiplayType;

    /// <summary>0 sign on the ground, 1 sign sent to summoning pools.</summary>
    [FieldOffset(0x5D)]
    [Source("1D8550 sends the summoning pool request instead of the normal one when it is 1")]
    public byte OwnSignKind;

    /// <summary>Play region the player's own sign was placed in.</summary>
    [FieldOffset(0x8C)]
    [Source("1D8550 looks it up in PlayRegionParam")]
    public int OwnSignPlayRegionId;

    /// <summary>Server ID of the player's own sign, 0 for none.</summary>
    [FieldOffset(0x278)]
    [Source("the server's answer stores it, withdrawing the sign clears it")]
    public ulong OwnSignId;

    /// <summary>Not named yet. Seen: copied to another object; set to 1.</summary>
    [FieldOffset(0x280)]
    public uint Unk_280;

    [FieldOffset(0x288)]
    [Source("first member of the list 1D6810 adds to")]
    public nint ShownSignsAllocator;

    /// <summary>List of other players' signs that are shown in the world.</summary>
    [FieldOffset(0x290)]
    [Source("1D6810 adds known signs near the player and drops the farthest above a maximum, 1D2ED0 hands new ones to the sign drawing 700490, 1D7BA0 takes finished ones out")]
    public nint ShownSignsHead;

    [FieldOffset(0x298)]
    [Source("1D6810 raises it, 1D7BA0 and 1D8D00 lower it")]
    public long ShownSignCount;

    [FieldOffset(0x2A0)]
    [Source("first member of the list 1D5D60 adds to")]
    public nint PoolsAllocator;

    /// <summary>List of the summoning pools in the loaded map.</summary>
    [FieldOffset(0x2A8)]
    [Source("1D5D60 adds a pool once it is set up, 1D8D00 removes those of an unloaded map block, 1D96C0 puts downloaded signs on them")]
    public nint PoolsHead;

    [FieldOffset(0x2B0)]
    [Source("count of the same list")]
    public long PoolCount;

    [FieldOffset(0x2B8)]
    [Source("first member of the list 1D93A0 adds to")]
    public nint PendingPoolsAllocator;

    /// <summary>List of summoning pools that still have to be set up.</summary>
    [FieldOffset(0x2C0)]
    [Source("1D93A0 adds the pools of a loaded map block, 1D3B60 sets each one up when its asset is ready and takes it out, 1D3300 removes those of an unloaded block")]
    public nint PendingPoolsHead;

    [FieldOffset(0x2C8)]
    [Source("1D93A0 raises it, 1D3300 and 1D3B60 lower it")]
    public long PendingPoolCount;

    [FieldOffset(0x4E8)]
    [Source("first member of the vector at 4F0")]
    public nint PoolAreasAllocator;

    /// <summary>Areas whose summoning pools the player's sign is sent to, 8 bytes each.</summary>
    [FieldOffset(0x4F0)]
    [Source("1D3A40 fills it from SignPuddleParam and shuffles it, 1D49C0 sends the sign to a few of them at a time, 1D8A30 empties it")]
    public nint PoolAreasBegin;

    [FieldOffset(0x4F8)]
    [Source("end of the same vector")]
    public nint PoolAreasEnd;

    [FieldOffset(0x500)]
    [Source("vector end of storage")]
    public nint PoolAreasCapacityEnd;

    /// <summary>Index of the area the next send starts with.</summary>
    [FieldOffset(0x508)]
    [Source("the update raises it by NetworkParam.signPuddleMatchAreasNum a send")]
    public int NextPoolArea;

    /// <summary>Seconds until the sign is sent to the next areas.</summary>
    [FieldOffset(0x50C)]
    [Source("the update counts it down and restarts it from NetworkParam.signPuddleSendInterval")]
    public float PoolSendRemaining;

    /// <summary>The player's sign is being sent to summoning pools.</summary>
    [FieldOffset(0x510)]
    [Source("1D3A40 sets it, 1D8A30 clears it when the sign is withdrawn, the update 1D49C0 sends only while it is set")]
    public bool IsPoolSignActive;

    /// <summary>Sign creation that runs now, or null.</summary>
    [FieldOffset(0x520)]
    [Source("1D2FA0 checks it, cleared by the destructor")]
    public nint CreateSignJob;

    [FieldOffset(0x528)]
    [Source("first member of the job queue counted at 550")]
    public nint CreateSignQueueAllocator;

    [FieldOffset(0x530)]
    [Source("second member of the same queue (7A9A00)")]
    public nint CreateSignQueueProxy;

    /// <summary>Sign creations waiting.</summary>
    [FieldOffset(0x550)]
    [Source("count of the job queue 1D74E0 pushes to")]
    public long QueuedCreateSignJobs;

    /// <summary>Update, removal or download of signs that runs now, or null.</summary>
    [FieldOffset(0x560)]
    [Source("1CBE00 cancels it")]
    public nint SignJob;

    [FieldOffset(0x568)]
    [Source("first member of the job queue counted at 590")]
    public nint SignQueueAllocator;

    [FieldOffset(0x570)]
    [Source("second member of the same queue (7A9A00)")]
    public nint SignQueueProxy;

    /// <summary>Updates, removals and downloads waiting.</summary>
    [FieldOffset(0x590)]
    [Source("1CBE00 empties the queue until this is 0")]
    public long QueuedSignJobs;

    /// <summary>Function that makes the regular download job of the first sign kind.</summary>
    [FieldOffset(0x5D8)]
    [Source("constructor 1CFD90 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint DownloadCallback;

    /// <summary>Seconds between downloads of one of the two sign kinds.</summary>
    [FieldOffset(0x5E0)]
    [Source("1D33A0 sets it from NetworkParam.signDownloadSpan")]
    public float DownloadInterval;

    /// <summary>Seconds until the next download; 0 downloads now.</summary>
    [FieldOffset(0x5E4)]
    [Source("1D2620 zeroes it when the furlcalling remedy is used")]
    public float DownloadRemaining;

    /// <summary>Function that makes the regular download job of the other sign kind.</summary>
    [FieldOffset(0x620)]
    [Source("constructor 1CFD90 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint SecondDownloadCallback;

    /// <summary>Seconds between downloads of the other sign kind.</summary>
    [FieldOffset(0x628)]
    [Source("1D33A0 sets it from NetworkParam.signDownloadSpan")]
    public float SecondDownloadInterval;

    /// <summary>Seconds until the next download; 0 downloads now.</summary>
    [FieldOffset(0x62C)]
    [Source("1D2620 zeroes it when the furlcalling remedy is used")]
    public float SecondDownloadRemaining;

    /// <summary>Function that makes the regular update job of the player's own sign.</summary>
    [FieldOffset(0x668)]
    [Source("constructor 1CFD90 stores it with the timer, A5CD00 lets it make the next job when the time is up")]
    public nint UpdateCallback;

    /// <summary>Seconds between telling the server that the player's own sign is still there.</summary>
    [FieldOffset(0x670)]
    [Source("1D33A0 sets it from NetworkParam.signUpdateSpan")]
    public float UpdateInterval;

    /// <summary>Seconds until the next such update.</summary>
    [FieldOffset(0x674)]
    [Source("part of the timer 1D33A0 sets up")]
    public float UpdateRemaining;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x678)]
    public uint Unk_678;
}
