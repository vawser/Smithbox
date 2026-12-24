using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCheatEOSImp. The Epic Online Services side of the game: the platform, the login and the anti-cheat session with its players.</summary>
[GameClass("CS::CSCheatEOSImp", Size = 0x118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct CSCheatEOS
{
    /// <summary>Handle of the EOS platform.</summary>
    [FieldOffset(0x0)]
    [Source("DE7700 stores the result of EOS_Platform_Create")]
    public nint Platform;

    /// <summary>Handle of the EOS reports interface.</summary>
    [FieldOffset(0x8)]
    [Source("DE7700 log \"EOS_Platform_GetReportsInterface Completed\"")]
    public nint ReportsInterface;

    /// <summary>Handle of the EOS anti-cheat client interface, 0 while there is none.</summary>
    [FieldOffset(0x10)]
    [Source("DE73C0 stores EOS_Platform_GetAntiCheatClientInterface")]
    public nint AntiCheatClient;

    /// <summary>Handle of the EOS connect interface, which handles the login. 0 when logged out.</summary>
    [FieldOffset(0x18)]
    [Source("passed to every EOS_Connect call of _Login and _Logout")]
    public nint ConnectInterface;

    /// <summary>EOS product user ID of this player as text: 32 characters and an end mark. Empty while not logged in.</summary>
    [FieldOffset(0x20)]
    [Source("log \"m_strLocalUserId is EMPTY\"")]
    public fixed byte LocalUserId[33];

    /// <summary>ID of the registered notification for anti-cheat messages to other players.</summary>
    [FieldOffset(0x48)]
    [Source("constructor registers the callback AddNotifyMessageToPeer")]
    public ulong MessageToPeerNotifyId;

    /// <summary>ID of the registered notification for an expiring login.</summary>
    [FieldOffset(0x50)]
    [Source("_Logout passes it to EOS_Connect_RemoveNotifyAuthExpiration")]
    public ulong AuthExpirationNotifyId;

    /// <summary>ID of the registered notification for changes of the login status.</summary>
    [FieldOffset(0x58)]
    [Source("DE1C60 AddNotifyLoginStatusChanged, _Logout removes it")]
    public ulong LoginStatusNotifyId;

    /// <summary>ID of the registered notification for actions required for a player.</summary>
    [FieldOffset(0x60)]
    [Source("_BeginSession AddNotifyPeerActionRequired, _EndSession removes it")]
    public ulong PeerActionNotifyId;

    /// <summary>ID of the registered notification for changes of a player's authentication.</summary>
    [FieldOffset(0x68)]
    [Source("_BeginSession AddNotifyPeerAuthStatusChanged, _EndSession removes it")]
    public ulong PeerAuthStatusNotifyId;

    /// <summary>The login attempt has finished, successfully or not.</summary>
    [FieldOffset(0x70)]
    [Source("set by the login callbacks, waited for by the login job DE1C60")]
    public bool IsLoginDone;

    /// <summary>Result of the login as an EOS result code; 0 = success. Only meaningful once the login has finished.</summary>
    [FieldOffset(0x74)]
    [Source("EOS result code stored by the login callbacks, set to 1 by reset DE30C0")]
    public int LoginResult;

    /// <summary>The EOS part has failed or lost its login. Cleared when it is reset.</summary>
    [FieldOffset(0x78)]
    [Source("read by DE3040 for the network flow, which raises OnDisconnectEOSServer")]
    public bool HasFailed;

    /// <summary>Kind of violation the anti-cheat client reported, as an EOS violation type; 0 = none.</summary>
    [FieldOffset(0x7C)]
    [Source("out value of EOS_AntiCheatClient_PollStatus in DE3150")]
    public int ViolationType;

    /// <summary>Allocator of the player map.</summary>
    [FieldOffset(0x80)]
    [Source("allocator of the std::map at 88")]
    public nint PeersAllocator;

    /// <summary>Players in the anti-cheat session, a map by session player.</summary>
    [FieldOffset(0x88)]
    [Source("head node of the std::map that _JoinUser fills")]
    public nint Peers;

    /// <summary>Number of players in the map.</summary>
    [FieldOffset(0x90)]
    [Source("size of the std::map at 88")]
    public ulong PeerCount;

    /// <summary>Seconds until the session begun at login is ended again; 0 = not counting.</summary>
    [FieldOffset(0x98)]
    [Source("set to 20 after _BeginSession in DE7250, counted down in DE3150, which then calls _EndSession")]
    public float SessionTimeRemaining;

    /// <summary>Error number shown to the player when the EOS part fails; 0 = none.</summary>
    [FieldOffset(0x9C)]
    [Source("shown in GR_System_Message 61FFB")]
    public int ErrorCode;

    /// <summary>Second error number, for failed platform requests such as the login ticket; 0 = none.</summary>
    [FieldOffset(0xA0)]
    [Source("shown with two digits in GR_System_Message 61FFC and 61FFE")]
    public byte PlatformErrorCode;

    /// <summary>Failed attempts in a row to renew the login; 0 after a success.</summary>
    [FieldOffset(0xA4)]
    [Source("log \"RequestEncryptedAppTicket Begin (RetryCount : %d)\"")]
    public int RenewalRetryCount;

    /// <summary>Seconds until the login renewal is tried again.</summary>
    [FieldOffset(0xA8)]
    [Source("set to 20 by DE8F00, counted down in DE3150 before _RenewalAuthExpiration")]
    public float RenewalRetryTimer;

    /// <summary>Function that receives the log messages of the EOS part. 0 once the login has finished.</summary>
    [FieldOffset(0xE8)]
    [Source("target of the std::function at B0, called by DE76B0, emptied by DE1C60")]
    public nint LogCallback;

    /// <summary>What the next security check step handles: 0 = requests from other players, 1 = their results.</summary>
    [FieldOffset(0xF0)]
    [Source("DE18A0 flips it between 0 and 1")]
    public byte SecurityCheckPhase;

    /// <summary>Random numbers for the security check data.</summary>
    [FieldOffset(0x100)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;
}
