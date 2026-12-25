using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSQuickMatchingCtrl. Step machine that finds the players of an expedition, brings them into one session and follows it to the end. The steps have names like STEP_SearchRegister, STEP_HostInvite, STEP_GuestReadyWait, STEP_HeroReSelect, STEP_MoveMap and STEP_InGame</summary>
[GameClass("CS::CSQuickMatchingCtrl", Vtable = 0x2C76BD8, Size = 0x2A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A8)]
public unsafe struct CSQuickMatchingCtrl
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSQuickMatchingCtrl Base;

    /// <summary>Settings and members of the match in progress (CSQuickMatchLobbyContext), or null.</summary>
    [FieldOffset(0xA8)]
    [Source("B50B70 and B51920 store it when a match starts, STEP_Unregister B5CB30 ends it")]
    public nint Context;

    /// <summary>Request the current step waits for, or null.</summary>
    [FieldOffset(0xB0)]
    [Source("update B5DA90 doesn't run the steps while it is set")]
    public nint StepJob;

    [FieldOffset(0xB8)]
    [Source("first member of the job queue counted at E0")]
    public nint JobQueueAllocator;

    [FieldOffset(0xC0)]
    [Source("second member of the same queue (80CAD0)")]
    public nint JobQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0xC8)]
    [Source("80C9D0 finds the first job through it")]
    public nint JobQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xD0)]
    [Source("80C9D0 wraps the position with it")]
    public ulong JobQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xD8)]
    [Source("80C9D0 reads the first job at it")]
    public ulong JobQueueStart;

    /// <summary>Background jobs waiting.</summary>
    [FieldOffset(0xE0)]
    [Source("update B5DA90 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Background job that runs now, or null.</summary>
    [FieldOffset(0xF0)]
    [Source("update B5DA90 moves the next job of the queue here")]
    public nint RunningJob;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0xF8)]
    public nint FD4Time;

    /// <summary>Seconds left to wait for a match.</summary>
    [FieldOffset(0x100)]
    [Source("inferred: update B5DA90 counts it down, two waiting steps test it for 0 (B53E47, B5A92F); no function was found that sets it")]
    public float MatchWaitRemaining;

    /// <summary>A match was started and no step has run for it yet.</summary>
    [FieldOffset(0x108)]
    [Source("B50B70 and B51920 set it when a match starts, update B5DA90 clears it once a step has run")]
    public bool IsNewMatch;

    /// <summary>The settings of the expedition are final.</summary>
    [FieldOffset(0x109)]
    [Source("B5E17B sets it when the host's settings arrive, the host's steps set it themselves; STEP_GuestReadyWait waits for it")]
    public bool HasMatchSettings;

    /// <summary>The expedition may start, nobody has to be waited for.</summary>
    [FieldOffset(0x10A)]
    [Source("STEP_MoveMap B590A0 sets it when everyone has loaded or time is up and tells the guests, guests take it from the host's message in B5E2FA")]
    public bool IsMapStartAllowed;

    /// <summary>The player's own map is loaded.</summary>
    [FieldOffset(0x10B)]
    [Source("inferred: MoveMapStep C347D0 sets it through B67490, STEP_MoveMap then reports to the others")]
    public bool IsMapLoaded;

    /// <summary>Joining the host's session failed.</summary>
    [FieldOffset(0x10D)]
    [Source("B501E0 sets it when joining the session fails, STEP_GuestReadyWait then goes back to waiting for a match")]
    public bool HasJoinFailed;

    /// <summary>The others were told that the player's map is loaded.</summary>
    [FieldOffset(0x10E)]
    [Source("STEP_MoveMap B590A0 sets it after sending the message")]
    public bool HasReportedMapLoaded;

    /// <summary>The members of the match are known.</summary>
    [FieldOffset(0x111)]
    [Source("STEP_GuestReadyWait and STEP_HostMultiGameIdWait set it after copying the session's players into the context")]
    public bool HasMemberList;

    /// <summary>The player hosts the expedition.</summary>
    [FieldOffset(0x113)]
    [Source("update B5DA90 sets it from the session's hosting state")]
    public bool IsHost;

    /// <summary>Option of the matching: penalties are off.</summary>
    [FieldOffset(0x116)]
    [Source("constructor B49E00 stores the option Game.Network.QuickMatch.IsDisablePenalty (76C6AFE)")]
    public bool IsPenaltyDisabled;

    /// <summary>Login state at the previous update.</summary>
    [FieldOffset(0x117)]
    [Source("update B5DA90 compares the login with it and ends the matching when the login is lost")]
    public bool WasLoggedIn;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x120)]
    public nint FD4Time_120;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x130)]
    public nint FD4Time_130;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x140)]
    public nint FD4Time_140;

    /// <summary>Seconds left to wait for everyone's map.</summary>
    [FieldOffset(0x148)]
    [Source("STEP_MoveMapStart sets it from NetworkParam.BattleRoyalMatchSearchMax for the host and BattleRoyalMatchSearchMin for others, STEP_MoveMap stops waiting at 0")]
    public float MapLoadRemaining;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x150)]
    public nint FD4Time_150;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x160)]
    public nint FD4Time_160;

    /// <summary>Seconds until the next try to find a match.</summary>
    [FieldOffset(0x168)]
    [Source("STEP_GuestReadyWait sets a random number times 5 after a failed join, STEP_SearchRegister waits until it is 0")]
    public float RetryRemaining;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x170)]
    public nint FD4Time_170;

    /// <summary>Seconds between finding all members and leaving for the map.</summary>
    [FieldOffset(0x178)]
    [Source("STEP_GuestReadyWait and STEP_HostMultiGameIdWait set 6, STEP_MoveMapWait waits until it is 0")]
    public float StartDelayRemaining;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x180)]
    public nint FD4Time_180;

    /// <summary>Seconds left to choose a character.</summary>
    [FieldOffset(0x188)]
    [Source("STEP_HeroReSelectWait counts it down, HeroSelectDialog 9D8190 shows it")]
    public float HeroSelectRemaining;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x190)]
    public nint FD4Time_190;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x1A0)]
    public nint FD4Time_1A0;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x1B0)]
    public nint FD4Time_1B0;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x1C0)]
    public nint FD4Time_1C0;

    /// <summary>Kind of the match: 0 for the usual one, 1 for one at the place of the player.</summary>
    [FieldOffset(0x1F4)]
    [Source("inferred: B56A90 copies it from the match's settings; the request B44630 names the player's own place for 1 and map m60_42_36_00 for 0")]
    public byte MatchKind;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x200)]
    public ulong Unk_200;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>Vector of pairs with one value per member.</summary>
    [FieldOffset(0x230)]
    [Source("STEP_HostMultiGameIdWait looks up each player in it, 8 bytes each")]
    public nint MemberNumbersBegin;

    /// <summary>End of the same vector.</summary>
    [FieldOffset(0x238)]
    [Source("STEP_HostMultiGameIdWait sets it to the start once the pairs are used")]
    public nint MemberNumbersEnd;

    [FieldOffset(0x240)]
    [Source("vector end of storage")]
    public nint MemberNumbersCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1F3BF82.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: passed as rdx to 1F3BF82; tested for 0; set to 0.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: passed as r8 to 1F3BF82; set to 0.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x268)]
    [Source("allocator update B5DA90 frees the nodes with")]
    public nint PendingNoticesAllocator;

    /// <summary>List of notices about members that wait to be applied.</summary>
    [FieldOffset(0x270)]
    [Source("update B5DA90 applies an entry to the member with its user ID after 5 seconds and takes it out")]
    public nint PendingNoticesHead;

    [FieldOffset(0x278)]
    [Source("update B5DA90 lowers it")]
    public long PendingNoticeCount;
}
