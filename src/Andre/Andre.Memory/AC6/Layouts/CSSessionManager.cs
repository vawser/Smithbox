using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSessionManagerImp. Its size isn't known: the struct ends at the last field found. The multiplayer session: creating, joining and leaving it, and the players in it</summary>
[GameClass("CS::CSSessionManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2AA)]
public unsafe struct CSSessionManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSSessionManagerImp; nop.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Platform library's handle of the session, 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("update stores it when the session has been created or joined, every session call passes it")]
    public int SessionHandle;

    /// <summary>1 creating, 2 creating failed, 3 hosting, 4 joining, 5 joining failed, 6 in someone else's session, 7 leaving. The game treats 0, 2 and 5 as no session.</summary>
    [FieldOffset(0xC)]
    [Source("14FAA60 sets 1, 14F5E00 sets 2, 14FBA20 sets 3, 14FB230 sets 4, 14F67E0 sets 5, 14FC550 sets 6, 14F68C0 sets 7, 14FD1B0 sets 0")]
    public int SessionState;

    /// <summary>How far the player is into the shared map: 0 none, 1 just joined, 2 waiting for the start, 3 all players in step, 4 changing the map, 5 loading, 6 playing.</summary>
    [FieldOffset(0x10)]
    [Source("joining 14FC550 sets 1, update 14F8180 sets 2, 14F8160 sets 3, 14F8150 sets 4, the map steps set 5 (126CFF0) and 6 (126DA00), hosting 14FBA20 sets 6 at once, 14FD260 sets 0")]
    public int WorldEntryState;

    /// <summary>Seconds an empty session is kept open; -1 for no limit.</summary>
    [FieldOffset(0x14)]
    [Source("update 14F8180 counts it down while hosting alone and leaves the session at 0; the constructor 14F36E0 sets -1")]
    public float RoomTimeRemaining;

    /// <summary>The host takes no more players.</summary>
    [FieldOffset(0x18)]
    [Source("14F6970 sets it and removes the guests, 14FC680 tests it when someone joins, creating 14FAA60 and joining 14FB230 clear it")]
    public bool IsClosedToJoins;

    /// <summary>The session was just made and nobody has joined yet.</summary>
    [FieldOffset(0x19)]
    [Source("14FAA60 sets it when a session is created, update 14F8180 clears it once more than one member is there or the player no longer hosts")]
    public bool IsNewRoom;

    /// <summary>Clearing up after a session waits for a cutscene or a map change to end.</summary>
    [FieldOffset(0x1A)]
    [Source("14FD260 sets it when the leftovers of a session can't be cleared yet, update 14F8180 tries again until it is done")]
    public bool IsCleanupPending;

    /// <summary>The event for being removed from the session waits for the map change.</summary>
    [FieldOffset(0x1B)]
    [Source("update 14F8180 sets it when the player is removed (81040007) while the map changes (WorldEntryState 4), and raises OnBeKickOut or OnJoinClearedRoom once that is over")]
    public bool IsKickEventPending;

    /// <summary>Leaving and kicking wait until it is cleared.</summary>
    [FieldOffset(0x1C)]
    [Source("MoveMapStep sets it when created and clears it when play starts")]
    public bool IsMapMoving;

    /// <summary>The other side has told that the session ends.</summary>
    [FieldOffset(0x1D)]
    [Source("inferred: AAA770 tests it, sets IsSessionEnding and clears it")]
    public bool HasSessionEndNotice;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1F)]
    public byte Unk_1F;

    /// <summary>Handle of the running "create session" request, 0 for none.</summary>
    [FieldOffset(0x20)]
    [Source("14FAA60 stores the platform request, update polls it and then starts hosting")]
    public int CreateRequest;

    /// <summary>Handle of the running "join session" request, 0 for none.</summary>
    [FieldOffset(0x24)]
    [Source("14FB230 stores the platform request, update polls it and then enters as a guest")]
    public int JoinRequest;

    /// <summary>Handle of the running "leave session" request, 0 for none.</summary>
    [FieldOffset(0x28)]
    [Source("14F68C0 stores the platform request, update polls it and then clears the session")]
    public int LeaveRequest;

    [FieldOffset(0x30)]
    [Source("created by the constructor")]
    public CSVoiceChatManager* VoiceChatManager;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x48)]
    [Source("online check 14F0F70 needs 2 here, 14F0CB0 waits while it is 0 or 1, 14F0B00 turns 3 and up into an error code")]
    public int SessionServiceState;

    [FieldOffset(0x60)]
    [Source("first member of the vector of players at 68")]
    public nint PlayersAllocator;

    /// <summary>Players in the session including the own one, 110h bytes each.</summary>
    [FieldOffset(0x68)]
    [Source("14FC680 adds a player who joined, update removes the ones who left")]
    public nint PlayersBegin;

    [FieldOffset(0x70)]
    [Source("end of the same vector")]
    public nint PlayersEnd;

    /// <summary>End of the memory made for players.</summary>
    [FieldOffset(0x78)]
    [Source("14FABB0 measures the reserved memory with it")]
    public nint PlayersCapacityEnd;

    /// <summary>Start of the host's data as the platform library knows them, while in someone else's session.</summary>
    [FieldOffset(0x80)]
    [Source("14FDBB0 gets its address as the receiver of what is sent to the host (14E34B0), 14FD1B0 empties it with 2ED6100")]
    public nint HostPlayer;

    /// <summary>User ID of the host while in someone else's session.</summary>
    [FieldOffset(0x90)]
    [Source("inferred: part of HostPlayer, 2ED6100 empties it in the clean-up 14FD1B0")]
    public ulong HostUserId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x150)]
    public byte Unk_150;

    /// <summary>Numbers of players by user ID.</summary>
    [FieldOffset(0x158)]
    [Source("93BEC0 empties it when hosting starts and in the clean-up 14FD260")]
    public CSSessionManager_158* PlayerNumbers;

    /// <summary>Most players in the session.</summary>
    [FieldOffset(0x160)]
    [Source("14FABB0 sizes the session by it, 4EC7C0 hands it to the creation of a session")]
    public int MaxPlayers;

    /// <summary>Player count for the multiplayer scaling of such rows, instead of the current count; the host only gets one above 0 in the network test.</summary>
    [FieldOffset(0x164)]
    [Source("733980 uses it as the player count where MultiPlayCorrectionParam.bOverrideSpEffect is 0, 14FC680 sends it to each player who joins; update 14F8180 takes it from the host in someone else's session and otherwise writes 0 while there is no TestSignManager")]
    public int OtherPlayerCountOverride;

    /// <summary>False during a boss fight. Only matters in the network test: without a TestSignManager the count is 0 anyway.</summary>
    [FieldOffset(0x168)]
    [Source("with a TestSignManager, update 14F8180 refreshes OtherPlayerCountOverride only while it is set; 47C010 clears it at the start of a boss fight and 47ED10 sets it at the end")]
    public bool IsPlayerCountUpdated;

    /// <summary>Points to a CS::CSPlayerDataMan</summary>
    [FieldOffset(0x170)]
    [Source("created by the constructor")]
    public nint PlayerDataMan;

    /// <summary>Seconds left for the players to get ready after joining.</summary>
    [FieldOffset(0x180)]
    [Source("14FC550 sets 60, update 14F8180 counts it down in WorldEntryState 1 and leaves the session at 0")]
    public float JoinTimeRemaining;

    /// <summary>Seconds left for the start after all players are ready.</summary>
    [FieldOffset(0x190)]
    [Source("14FC550 sets 60, update 14F8180 counts it down in WorldEntryState 2 and leaves the session at 0")]
    public float StartTimeRemaining;

    [FieldOffset(0x198)]
    [Source("created by the constructor")]
    public CSSessionQos* SessionQos;

    /// <summary>Updates left after waiting for a session to be joined; 0 when none.</summary>
    [FieldOffset(0x1A0)]
    [Source("JoinSessionWaitJob 1171290 sets 10, update 14F8180 lowers it by one while a session runs")]
    public byte JoinWaitUpdates;

    [FieldOffset(0x1D0)]
    [Source("constructor 14F36E0 stores this object with the task's function")]
    public CSSessionManager* Task1Owner;

    /// <summary>Function the first task calls.</summary>
    [FieldOffset(0x1D8)]
    [Source("constructor 14F36E0 stores the update 14F8180")]
    public nint Task1Function;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 28 of CS::CSSessionManagerImp.</summary>
    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1F8)]
    [Source("constructor 14F36E0 stores this object with the task's function")]
    public CSSessionManager* Task2Owner;

    /// <summary>Function the second task calls.</summary>
    [FieldOffset(0x200)]
    [Source("constructor 14F36E0 stores 14FB120")]
    public nint Task2Function;

    /// <summary>Object with the key for the ciphers of a session.</summary>
    [FieldOffset(0x208)]
    [Source("constructor 14F36E0 makes it, 14FDC50 makes both ciphers with it")]
    public nint CipherKey;

    /// <summary>First of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x210)]
    [Source("14FDC50 makes it with CipherKey, 14FABB0 hands it to the session settings, clean-up 14FD1B0 deletes it")]
    public nint FirstCipher;

    /// <summary>Second of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x218)]
    [Source("14FDC50 makes it with CipherKey, 14FABB0 hands it to the session settings, clean-up 14FD1B0 deletes it")]
    public nint SecondCipher;

    [FieldOffset(0x228)]
    [Source("first member of the vector at 230")]
    public nint DelayedPacketsAllocator;

    /// <summary>Packets held back to act like a slow connection, 28h bytes each: receiver, data, size, packet ID, kind and when to send.</summary>
    [FieldOffset(0x230)]
    [Source("14F7940 adds a packet here in place of sending it while MaxSendDelaySetting is above 0, update 14F8180 sends the ones that are due")]
    public nint DelayedPacketsBegin;

    [FieldOffset(0x238)]
    [Source("end of the same vector")]
    public nint DelayedPacketsEnd;

    [FieldOffset(0x240)]
    [Source("vector end of storage")]
    public nint DelayedPacketsCapacityEnd;

    /// <summary>Random numbers for the delays.</summary>
    [FieldOffset(0x258)]
    [Source("14F7940 draws the delay between MinSendDelay and MaxSendDelay with it")]
    public nint SendDelayRandom;

    /// <summary>Shortest delay of a held back packet, in seconds.</summary>
    [FieldOffset(0x260)]
    [Source("14F7940 copies it from MinSendDelaySetting when it holds a packet back")]
    public float MinSendDelay;

    /// <summary>Longest delay of a held back packet, in seconds.</summary>
    [FieldOffset(0x264)]
    [Source("14F7940 copies it from MaxSendDelaySetting and keeps it above the shortest")]
    public float MaxSendDelay;

    /// <summary>Shortest delay asked for, in seconds.</summary>
    [FieldOffset(0x298)]
    [Source("14F7940 reads it; nothing sets it but the constructor")]
    public float MinSendDelaySetting;

    /// <summary>Longest delay asked for, in seconds; 0 sends at once.</summary>
    [FieldOffset(0x29C)]
    [Source("14F7940 holds packets back only while it is above 0; nothing sets it but the constructor")]
    public float MaxSendDelaySetting;

    /// <summary>Packets waiting to be read, for debugging: 12 bytes per packet ID with their number, their bytes and the most bytes. Null unless switched on.</summary>
    [FieldOffset(0x2A0)]
    [Source("14F6CC0 makes it with 73 entries, 14F5450 counts a packet that arrives and 14F7500 and 14F7650 take it off when it is read")]
    public nint ReceiveStats;

    /// <summary>Collect receive statistics from the next session on.</summary>
    [FieldOffset(0x2A8)]
    [Source("14F6CC0 copies it to the next byte when a session is made or joined")]
    public bool IsReceiveStatsWanted;

    /// <summary>Receive statistics are collected in this session.</summary>
    [FieldOffset(0x2A9)]
    [Source("14F5450 counts a packet only while it is set")]
    public bool IsReceiveStatsOn;
}
