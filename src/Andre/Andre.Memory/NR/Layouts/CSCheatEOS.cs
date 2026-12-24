using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCheatEOSImp. Its size isn't known: the struct ends at the last field found. Client side of the EOS anti-cheat: its EOS Connect login, its session and the players registered with it</summary>
[GameClass("CS::CSCheatEOSImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSCheatEOS
{
    /// <summary>Handle of the EOS platform, or null.</summary>
    [FieldOffset(0x0)]
    [Source("F29F40 creates it, update F27380 ticks it, the destructor F266E0 releases it")]
    public nint Platform;

    /// <summary>EOS anti-cheat client interface, or null.</summary>
    [FieldOffset(0x8)]
    [Source("F29CF0 fetches it, log text \"EOS_Platform_GetAntiCheatClientInterface\"")]
    public nint AntiCheatClient;

    /// <summary>EOS Connect interface used for the login. Null while logged out.</summary>
    [FieldOffset(0x10)]
    [Source("F298C0 fetches it from the platform, the login F2B370 uses it")]
    public nint ConnectInterface;

    /// <summary>EOS product user ID of the player as text: 32 characters and the end mark. Empty while logged out.</summary>
    [FieldOffset(0x18)]
    [Source("log text \"m_strLocalUserId is EMPTY\" in F28CD0; the login callbacks F292E0 and F291D0 write it")]
    public fixed byte LocalUserId[33];

    /// <summary>EOS notification ID for anti-cheat messages to other players. 0 when not registered.</summary>
    [FieldOffset(0x40)]
    [Source("the constructor F26160 registers callback F27DE0, F2A060 reads it")]
    public ulong MessageToPeerNotifyId;

    /// <summary>EOS notification ID for a login that is about to expire. 0 when not registered.</summary>
    [FieldOffset(0x48)]
    [Source("F29B50 registers callback F29030, F2AE10 removes it")]
    public ulong AuthExpirationNotifyId;

    /// <summary>EOS notification ID for changes of the login status. 0 when not registered.</summary>
    [FieldOffset(0x50)]
    [Source("F29B50 registers callback F290B0, F2AE10 removes it")]
    public ulong LoginStatusNotifyId;

    /// <summary>EOS notification ID for actions required against another player. 0 when not registered.</summary>
    [FieldOffset(0x58)]
    [Source("F28CD0 \"AddNotifyPeerActionRequired\" sets it, F2A060 removes it")]
    public ulong PeerActionNotifyId;

    /// <summary>EOS notification ID for changes in the verification of other players. 0 when not registered.</summary>
    [FieldOffset(0x60)]
    [Source("F28CD0 \"AddNotifyPeerAuthStatusChanged\" sets it, F2A060 removes it")]
    public ulong PeerAuthStatusNotifyId;

    /// <summary>The login attempt has finished, successfully or not. After a renewal only a failure sets it again.</summary>
    [FieldOffset(0x68)]
    [Source("the login callbacks F292E0 and F291D0 set it on success and on failure, F2B370 on ticket errors; F298C0 clears it at the start of a login, F2CA10 at the start of a renewal")]
    public bool IsLoginDone;

    /// <summary>Result of the last login as an EOS result code; 0 = success. Only meaningful once the login has finished.</summary>
    [FieldOffset(0x6C)]
    [Source("the login callbacks F292E0 and F291D0 store the EOS result, F29B50 tests it for 0, the resets F272E0 and F27330 store 1")]
    public int LoginResult;

    /// <summary>The EOS part has failed or lost its login. Cleared when it is reset.</summary>
    [FieldOffset(0x70)]
    [Source("F27380, F290B0, F28CD0, F27F60 and F2B620 set it, the resets F272E0 and F27330 clear it, F27190 reads it for the network checks")]
    public bool HasFailed;

    /// <summary>Violation reported by the anti-cheat client, as an EOS_ACCVT value. 0 for none.</summary>
    [FieldOffset(0x74)]
    [Source("update F27380 stores what EOS_AntiCheatClient_PollStatus returns; the log names the EOS_ACCVT values")]
    public int ViolationType;

    /// <summary>Reason of the action the anti-cheat required for the player, as an EOS_ACCCAR value.</summary>
    [FieldOffset(0x78)]
    [Source("F28570 stores it when the action asked for is 1, log texts name the EOS_ACCCAR values; F27120 reads it")]
    public int ActionReason;

    [FieldOffset(0x80)]
    [Source("allocator of the map F28910 \"_AddUser\" fills")]
    public nint PeersAllocator;

    /// <summary>Players in the anti-cheat session, a map by session player.</summary>
    [FieldOffset(0x88)]
    [Source("F28910 \"_AddUser\" adds to it, F29650 \"_DeleteUser\" removes from it, F2B990 searches it")]
    public nint Peers;

    /// <summary>Number of registered players.</summary>
    [FieldOffset(0x90)]
    [Source("F28910 compares it with the size limit of the map")]
    public ulong PeerCount;

    /// <summary>Which multiplayer sessions use the anti-cheat session. 1 team session, 2 expedition session, 0 none.</summary>
    [FieldOffset(0x98)]
    [Source("F271D0 adds the flag it is given: DFE740 gives 1, DF2A20 and DF5500 give 2; F2A060 clears it")]
    public byte SessionFlags;

    /// <summary>Seconds left of the anti-cheat session that is begun at login. 0 when it isn't running.</summary>
    [FieldOffset(0x9C)]
    [Source("F29A54 sets 125, update F27380 counts it down and then ends the session")]
    public float SessionTimeRemaining;

    /// <summary>Error number of the step that failed; 0 = none.</summary>
    [FieldOffset(0xA0)]
    [Source("the steps of start, login and session store a base number of their own plus the EOS result; F2D000 shows it in GR_System_Message 61FFB, F272C0 clears it")]
    public int ErrorCode;

    /// <summary>Error number of a failed platform request, such as the login ticket; 0 = none.</summary>
    [FieldOffset(0xA4)]
    [Source("F2B370 sets 1 to 3 at login, F2B710 15h to 17h at a renewal, F2A6C0 and F2CCA0 0Ah and 0Bh after UGCStatusJob; shown in GR_System_Message 61FFC")]
    public byte PlatformErrorCode;

    /// <summary>Number of login renewals that failed in a row.</summary>
    [FieldOffset(0xA8)]
    [Source("F2B620 raises it and sets it back to 0 at the second failure, log text \"RetryCount\" in F2CA10")]
    public int RenewalRetryCount;

    /// <summary>Seconds until the next attempt to renew the login.</summary>
    [FieldOffset(0xAC)]
    [Source("F2B620 sets 20, update F27380 counts it down and calls F2CA10")]
    public float RenewalRetryTimer;

    /// <summary>Function that receives the log lines of EOS.</summary>
    [FieldOffset(0xE8)]
    [Source("last member of a std::function at B0; the EOS logging callback F29EF0 calls it")]
    public nint LogCallback;
}
