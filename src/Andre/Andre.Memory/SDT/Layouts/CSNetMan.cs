using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetManImp. Owns the online parts taken over from the older games: signs, messages, bloodstains, ghosts and the state of the sculptor's idols</summary>
[GameClass("NS_SPRJ::FrpgNetManImp", Vtable = 0x29B3958, Size = 0xC40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC40)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Online play is running this frame.</summary>
    [FieldOffset(0x10)]
    [Source("update 77B230 copies it from the network step, message and ghost code (760020, 7616B0) does nothing while it is 0")]
    public bool IsOnlinePlayRunning;

    /// <summary>Online parts may work this frame.</summary>
    [FieldOffset(0x11)]
    [Source("update 77B230 combines the setting C30 with byte 12 into it, constructor 779E50 sets 1")]
    public bool IsNetworkEnabled;

    /// <summary>Online parts were asked for by the title screen or the options.</summary>
    [FieldOffset(0x12)]
    [Source("AFD7C0, DFF280, E04D50, E07110 and E072D0 set it from the title and the options, update 77B230 reads it")]
    public bool IsNetworkWanted;

    /// <summary>Channel in use; players only meet on the same one.</summary>
    [FieldOffset(0x13)]
    [Source("77F9C0 copies it from the network step at sign-in, 776090 and 776400 read it")]
    public byte Channel;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::FrpgNetSysStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint EzChildStep_FrpgNetSysStep;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded NS_SPRJ::CSSetFinishHelper&lt;NS_SPRJ::FrpgNetSysStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint SetFinishHelper_FrpgNetSysStep;

    [FieldOffset(0x40)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    /// <summary>NAT type of the player's connection; always 1 here.</summary>
    [FieldOffset(0xA30)]
    [Source("constructor 779E50 and 77B560 store what 106A2F0 returns, which is always 1; 7B04E0 copies it to NatType of the player data")]
    public int NatType;

    /// <summary>Worst NAT type among the players of the session, 0 when it isn't known for one of them.</summary>
    [FieldOffset(0xA34)]
    [Source("8E7610 takes the largest NatType of all players of the session, 0 when one has none; debug text of 8E2440 for the worst NAT type in the session")]
    public int WorstNatType;

    /// <summary>An event script has turned the online parts off for now.</summary>
    [FieldOffset(0xA38)]
    [Source("EMEVD 2003[70] sets it through 904EF0, debug menu 77BE30 \"diable net game contents\", 6DF060 hides the player's sign while it is set")]
    public bool IsNetworkDisabledByEvent;

    /// <summary>The multiplayer privilege of the account should be checked.</summary>
    [FieldOffset(0xA39)]
    [Source("InGameStep A64F20 runs CSMultiplayPrivilegeCheckStep while it is set, then clears it; 77B110 clears it too")]
    public bool IsPrivilegeCheckRequested;

    /// <summary>The platform isn't told that real-time multiplayer is in use.</summary>
    [FieldOffset(0xA3A)]
    [Source("debug text of 77BE30 for turning off the platform's real-time multiplayer feature; 77B210 sets it when a session is left or ends and clears it when one is joined or hosted, TestNetStep A7A080 reports the feature to the platform (106A3A0) only while it is 0")]
    public bool IsMultiplayFeatureOff;

    /// <summary>The session has been closed this frame.</summary>
    [FieldOffset(0xA3B)]
    [Source("session event 8E6170 sets it, update 77B230 clears it each frame")]
    public bool HasSessionClosed;

    /// <summary>The network connection was seen working since the last reset.</summary>
    [FieldOffset(0xA3C)]
    [Source("status update 77C8D0 sets it when the connection is seen")]
    public bool HasLanConnected;

    /// <summary>The network connection was lost.</summary>
    [FieldOffset(0xA3D)]
    [Source("status update 77C8D0 sets it, online step 1060670 then calls OnLanCutError and shows message 1005")]
    public bool HasLanDisconnected;

    /// <summary>A signed-in user was seen since the last reset.</summary>
    [FieldOffset(0xA3E)]
    [Source("status update 77C8D0 sets it while the platform reports a signed-in user (1BDF220)")]
    public bool HasSignedIn;

    /// <summary>The user signed out of the platform.</summary>
    [FieldOffset(0xA3F)]
    [Source("status update 77C8D0 sets it, NetworkCheck D2A400 shows message 1040 for it")]
    public bool HasSignedOut;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xA40)]
    [Source("online step 1060670 raises OnPartyChatError for it; the test 1BDF210 in 77C8D0 always answers no")]
    public bool HasPartyChatError;

    /// <summary>Not used in this game.</summary>
    [FieldOffset(0xA41)]
    [Source("status update 77C8D0 is the only place that sets it, behind the same test 1BDF210 that always answers no")]
    public bool HasPartyChatEnded;

    /// <summary>A user is signed in on this computer.</summary>
    [FieldOffset(0xA42)]
    [Source("sign-in event 97D2A0 sets it through 77AFA0, debug text of 77C8D0 \"local sign-in\"")]
    public bool IsLocalSignedIn;

    /// <summary>A local user was seen since the last reset.</summary>
    [FieldOffset(0xA43)]
    [Source("status update 77C8D0 sets it while a local user is there")]
    public bool HasLocalSignedIn;

    /// <summary>The local user signed out.</summary>
    [FieldOffset(0xA44)]
    [Source("status update 77C8D0 sets it when the local user is gone")]
    public bool HasLocalSignedOut;

    /// <summary>Last connection status the platform gave.</summary>
    [FieldOffset(0xA48)]
    [Source("status update 77C8D0 keeps the answer of 1BDF1C0, which is always 1")]
    public int LastNetworkStatus;

    /// <summary>The connection status was reset and counts as good until the platform reports a different one.</summary>
    [FieldOffset(0xA4C)]
    [Source("debug text of 77C8D0 says the connection status has been reset")]
    public bool IsStatusReset;

    /// <summary>The system was seen suspended since the last reset.</summary>
    [FieldOffset(0xA4D)]
    [Source("status update 77C8D0 sets it from the session manager's byte 118")]
    public bool HasSuspended;

    /// <summary>The connection was lost because the system was suspended.</summary>
    [FieldOffset(0xA4E)]
    [Source("status update 77C8D0 sets it when the session manager's byte 118 is seen while online play runs and nothing was lost before, online step 1060670 raises OnSuspendResumeLanDisconnect")]
    public bool HasResumedFromSuspend;

    /// <summary>Not named yet. Seen: used in or with a calculation with CSNetMan&lt;NS_SPRJ::FrpgNetManImp&gt;+A4E HasResumedFromSuspend.</summary>
    [FieldOffset(0xA4F)]
    public byte Unk_A4F;

    /// <summary>The account has no online subscription. Not used on PC.</summary>
    [FieldOffset(0xA50)]
    [Source("NetworkCheck D2A400 shows message 100A for it; only the debug switch C3C sets it in 77C8D0")]
    public bool HasSubscriptionError;

    /// <summary>The account isn't allowed to play online.</summary>
    [FieldOffset(0xA51)]
    [Source("CSMultiplayPrivilegeCheckStep STEP_ApplyResult 1066380 sets it on failure, NetworkCheck D2A400 shows message 1024 for it")]
    public bool HasPrivilegeError;

    /// <summary>Online play is blocked because the frame rate check failed.</summary>
    [FieldOffset(0xA52)]
    [Source("CSNetFpsCheckStep STEP_ApplyResult 1068A80 sets it, NetworkCheck D2A400 shows message 1041 for it")]
    public bool HasFrameRateError;

    /// <summary>The connection to the game server was lost.</summary>
    [FieldOffset(0xA53)]
    [Source("status update 77C8D0 sets it when the server client drops while logged in, online step 1060670 raises OnDisconnectGameServer")]
    public bool HasGameServerDisconnected;

    /// <summary>The installed extra content changed and the game has to return to the title.</summary>
    [FieldOffset(0xA54)]
    [Source("679EE0 sets it, shows system message 4201 and returns to the title; A6D490 calls it when DlcState of CSDlcImp is 2, 1130DE0 by the answers of CSDlcImp")]
    public bool HasContentError;

    /// <summary>First half of the date and time of the sign-in.</summary>
    [FieldOffset(0xA58)]
    [Source("77F9C0 stores the current date and time (1A05BB0) here at sign-in")]
    public nint SignInTime;

    /// <summary>Second half of the date and time of the sign-in.</summary>
    [FieldOffset(0xA60)]
    [Source("77F9C0 stores the second half of the same time")]
    public nint SignInTimeSecond;

    /// <summary>First half of the user's online ID.</summary>
    [FieldOffset(0xA68)]
    [Source("77F9C0 stores 16 bytes at sign-in, 792D50 gives them to the player's own ghost")]
    public ulong UserId;

    /// <summary>Second half of the user's online ID.</summary>
    [FieldOffset(0xA70)]
    [Source("second half of the same 16 bytes, 76A010 compares both halves")]
    public ulong UserIdHigh;

    /// <summary>Map the player is in, as used for matching.</summary>
    [FieldOffset(0xA78)]
    [Source("update 77B230 copies it from PendingMapId, 75E360 gives it to all online records")]
    public int MapId;

    /// <summary>Map ID as the world block data gives it (80F9F0).</summary>
    [FieldOffset(0xA7C)]
    [Source("update 77B230 copies it from AE8, 689E00 returns it")]
    public int SecondMapId;

    /// <summary>Play region the player is in, as used for matching.</summary>
    [FieldOffset(0xA80)]
    [Source("update 77B230 copies it from the pending value, 78ADE0 looks it up as a play region")]
    public int PlayRegionId;

    /// <summary>Player position used for distances to signs, messages and ghosts.</summary>
    [FieldOffset(0xA84)]
    [Source("update 77B230 copies it from the pending value, 76A010 and 789510 measure distances from it")]
    public Vector3 PlayerPosition;

    /// <summary>Radians.</summary>
    [FieldOffset(0xA90)]
    [Source("update 77B230 copies it from the pending value, A75C60 takes the Y part of the player's rotation")]
    public float PlayerYaw;

    /// <summary>Character type of the player: own world, host or guest.</summary>
    [FieldOffset(0xA94)]
    [Source("update 77B230 copies it from B00, A75C60 fills that from 9EEEC0 on the main player")]
    public int PlayerChrType;

    /// <summary>Level of the player, a leftover of Dark Souls III.</summary>
    [FieldOffset(0xA9C)]
    [Source("update 77B230 copies it from the pending value, A75C60 reads it through 677500, 78ADE0 compares it with a sign's level")]
    public int PlayerLevel;

    /// <summary>Number of maps in the list of nearby maps, 16 at most.</summary>
    [FieldOffset(0xAA0)]
    [Source("update 77B230 copies it with the list behind it, 7787F0 and 772540 go through that many entries")]
    public int NearbyMapCount;

    /// <summary>Maps around the player that online objects are asked for.</summary>
    [FieldOffset(0xAA4)]
    [Source("7787F0 searches the list, A75C60 fills the pending copy from the world block")]
    public fixed int NearbyMapIds[16];

    /// <summary>Becomes MapId at the next update.</summary>
    [FieldOffset(0xAE4)]
    [Source("A75C60 writes it from the player's current block")]
    public int PendingMapId;

    /// <summary>Becomes SecondMapId at the next update.</summary>
    [FieldOffset(0xAE8)]
    [Source("A75C60 writes it from 80F9F0")]
    public int PendingSecondMapId;

    /// <summary>Becomes PlayRegionId at the next update.</summary>
    [FieldOffset(0xAEC)]
    [Source("A75C60 writes it from FieldArea")]
    public int PendingPlayRegionId;

    /// <summary>Becomes PlayerPosition at the next update.</summary>
    [FieldOffset(0xAF0)]
    [Source("A75C60 writes the main player's position")]
    public Vector3 PendingPlayerPosition;

    /// <summary>Becomes PlayerYaw at the next update.</summary>
    [FieldOffset(0xAFC)]
    [Source("A75C60 writes the main player's rotation Y")]
    public float PendingPlayerYaw;

    /// <summary>Becomes PlayerChrType at the next update.</summary>
    [FieldOffset(0xB00)]
    [Source("A75C60 writes the character type of the main player")]
    public int PendingPlayerChrType;

    /// <summary>Becomes PlayerLevel at the next update.</summary>
    [FieldOffset(0xB08)]
    [Source("A75C60 writes what 677500 returns")]
    public int PendingPlayerLevel;

    /// <summary>Becomes NearbyMapCount at the next update.</summary>
    [FieldOffset(0xB0C)]
    [Source("A75C60 copies it from the world block of the player")]
    public int PendingNearbyMapCount;

    /// <summary>Becomes NearbyMapIds at the next update.</summary>
    [FieldOffset(0xB10)]
    [Source("A75C60 copies the list from the world block of the player")]
    public fixed int PendingNearbyMapIds[16];

    /// <summary>Connections to other players that are open now.</summary>
    [FieldOffset(0xB50)]
    [Source("FrpgNetConnectManStep STEP_Update 772540 writes it, debug text for active connections")]
    public int ActiveConnectionCount;

    /// <summary>Connections that also serve other maps.</summary>
    [FieldOffset(0xB54)]
    [Source("FrpgNetConnectManStep STEP_Update 772540 writes it, debug text for ambassador connections")]
    public int AmbassadorConnectionCount;

    /// <summary>Number of entries in WantedMapIds.</summary>
    [FieldOffset(0xB58)]
    [Source("FrpgNetConnectManStep STEP_Update 772540 writes it next to the list")]
    public int WantedMapCount;

    /// <summary>Maps the game wants connections for.</summary>
    [FieldOffset(0xB5C)]
    [Source("FrpgNetConnectManStep STEP_Update 772540 fills it, debug text for the map IDs to connect to")]
    public fixed int WantedMapIds[16];

    /// <summary>Connections that were skipped.</summary>
    [FieldOffset(0xB9C)]
    [Source("FrpgNetConnectManStep STEP_Update 772540 writes it, debug text for skipped node connections")]
    public int SkippedConnectionCount;

    /// <summary>Summon signs.</summary>
    [FieldOffset(0xBA0)]
    [Source("created by 77C410, 7892C0 reads it")]
    public FrpgNetSosDb* SosDb;

    /// <summary>Ghosts of other players that walk by.</summary>
    [FieldOffset(0xBA8)]
    [Source("created by 77C410, 7920B0 reads it")]
    public FrpgNetWanderingGhostDb* WanderingGhostDb;

    /// <summary>Player messages.</summary>
    [FieldOffset(0xBB0)]
    [Source("created by 77C410, 75E090 reads it")]
    public FrpgNetBloodMessageDb* BloodMessageDb;

    /// <summary>Bloodstains and their death replays.</summary>
    [FieldOffset(0xBB8)]
    [Source("created by 77C410, 769AE0 reads it")]
    public FrpgNetBloodStainDb* BloodStainDb;

    /// <summary>State of the sculptor's idols.</summary>
    [FieldOffset(0xBC0)]
    [Source("created by 77C410, 76F8D0 lights an idol in it")]
    public FrpgNetBonfireDb* BonfireDb;

    /// <summary>Spirit statues of other players.</summary>
    [FieldOffset(0xBC8)]
    [Source("created by 77C410, freed by 77C160")]
    public FrpgNetSpiritualStatueDb* SpiritualStatueDb;

    /// <summary>Events that other players trigger in this world.</summary>
    [FieldOffset(0xBD0)]
    [Source("created by 77C410, freed by 77C160")]
    public FrpgNetEventMeddleDb* EventMeddleDb;

    /// <summary>Magic that grows stronger when many players use it, a leftover.</summary>
    [FieldOffset(0xBD8)]
    [Source("created by 77C410, 7866A0 reads it")]
    public FrpgNetResonanceMagicDb* ResonanceMagicDb;

    /// <summary>Online rankings.</summary>
    [FieldOffset(0xBE0)]
    [Source("created by 77C410, freed by 77C160")]
    public FrpgNetRankingDb* RankingDb;

    /// <summary>Penalty for leaving sessions early.</summary>
    [FieldOffset(0xC00)]
    [Source("77C410 creates it, 77C160 frees it, MoveMapStep A6F060 fetches it")]
    public CSNetPenaltyManager* PenaltyManager;

    [FieldOffset(0xC20)]
    [Source("constructor 779E50 stores this object with the task's function")]
    public CSNetMan* TaskOwner;

    [FieldOffset(0xC28)]
    [Source("constructor 779E50 stores the member function the task calls")]
    public nint TaskFunction;

    /// <summary>Setting that allows the online parts.</summary>
    [FieldOffset(0xC30)]
    [Source("constructor 779E50 reads it from the setting FrpgNet.EnableFrpgNet (9706F0), update 77B230 tests it")]
    public bool IsNetworkEnabledSetting;

    /// <summary>Channel asked for in the debug menu.</summary>
    [FieldOffset(0xC31)]
    [Source("constructor 779E50 sets 7, debug menu 77BE30 lets it go from 0 to 15")]
    public byte ChannelSetting;

    /// <summary>Test request: act as if the network cable was pulled.</summary>
    [FieldOffset(0xC32)]
    [Source("debug menu 77BE30 sets it, status update 77C8D0 treats the connection as cut once and clears it")]
    public bool DebugLanCut;

    /// <summary>Test request: leave the game server.</summary>
    [FieldOffset(0xC33)]
    [Source("debug menu 77BE30 sets it, status update 77C8D0 ends the login once and clears it")]
    public bool DebugServerDisconnect;

    /// <summary>Test request: act as if the user signed out.</summary>
    [FieldOffset(0xC34)]
    [Source("debug menu 77BE30 sets it, status update 77C8D0 sets HasSignedOut once and clears it")]
    public bool DebugSignOut;

    /// <summary>Test request: act as if the platform reported a network error.</summary>
    [FieldOffset(0xC35)]
    [Source("debug menu 77BE30 sets it, status update 77C8D0 treats the connection status as bad once and clears it")]
    public bool DebugNetworkError;

    /// <summary>Connection status of this frame; 0 and 1 count as good.</summary>
    [FieldOffset(0xC38)]
    [Source("status update 77C8D0 writes it each time from what 1BDF1C0 returned, debug menu 77BE30 shows it")]
    public int NetworkStatus;

    /// <summary>Test request: act as if the online subscription was missing.</summary>
    [FieldOffset(0xC3C)]
    [Source("status update 77C8D0 turns it into HasSubscriptionError and clears it")]
    public bool DebugSubscriptionError;

    /// <summary>Test request: act as if the account wasn't allowed to play online.</summary>
    [FieldOffset(0xC3D)]
    [Source("status update 77C8D0 turns it into HasPrivilegeError and clears it")]
    public bool DebugPrivilegeError;
}
