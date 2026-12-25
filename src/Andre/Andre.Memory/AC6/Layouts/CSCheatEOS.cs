using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCheatEOS. The Epic Online Services side of the game: the platform, the login and the anti-cheat session with its players.</summary>
[GameClass("CS::CSCheatEOS", Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct CSCheatEOS
{
    /// <summary>Handle of the EOS platform.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 166E810 creates it with 1674330 (EOS_Platform_Create), update 1670C30 ticks it, destructor 166F310 releases it")]
    public nint Platform;

    /// <summary>Handle of the EOS reports interface.</summary>
    [FieldOffset(0x8)]
    [Source("1674330 stores it, log \"EOS_Platform_GetReportsInterface Completed\"")]
    public nint ReportsInterface;

    /// <summary>Handle of the EOS anti-cheat client interface, null while there is none.</summary>
    [FieldOffset(0x10)]
    [Source("1671C50 and 1674930 pass it to every anti-cheat call; constructor log \"GetAntiCheatClientInterface\"")]
    public nint AntiCheatClient;

    /// <summary>Handle of the EOS connect interface, which handles the login. Null when logged out.</summary>
    [FieldOffset(0x18)]
    [Source("1675750 passes it to EOS_Connect_RemoveNotifyAuthExpiration, 1670C30 to EOS_Connect_GetLoginStatus")]
    public nint ConnectInterface;

    /// <summary>EOS product user ID of this player as text: 32 characters and an end mark. Empty while not logged in.</summary>
    [FieldOffset(0x20)]
    [Source("1671C50 log \"m_strLocalUserId is EMPTY\"; reset 1670BC0 clears 33 bytes")]
    public fixed byte LocalUserId[33];

    /// <summary>ID of the registered notification for anti-cheat messages to other players.</summary>
    [FieldOffset(0x48)]
    [Source("the constructor 166E810 registers callback 1671810 with the anti-cheat client and stores the result; 1675200 tests it before it removes the players")]
    public ulong MessageToPeerNotifyId;

    /// <summary>ID of the registered notification for an expiring login.</summary>
    [FieldOffset(0x50)]
    [Source("166F7D0 registers callback 1672810, 1675750 removes it with EOS_Connect_RemoveNotifyAuthExpiration")]
    public ulong AuthExpirationNotifyId;

    /// <summary>ID of the registered notification for changes of the login status.</summary>
    [FieldOffset(0x58)]
    [Source("166F7D0 AddNotifyLoginStatusChanged, 1675750 removes it")]
    public ulong LoginStatusNotifyId;

    /// <summary>ID of the registered notification for actions required for a player.</summary>
    [FieldOffset(0x60)]
    [Source("1671C50 AddNotifyPeerActionRequired, 1674930 removes it")]
    public ulong PeerActionNotifyId;

    /// <summary>ID of the registered notification for changes of a player's authentication.</summary>
    [FieldOffset(0x68)]
    [Source("1671C50 AddNotifyPeerAuthStatusChanged, 1674930 removes it")]
    public ulong PeerAuthStatusNotifyId;

    /// <summary>The login attempt has finished, successfully or not.</summary>
    [FieldOffset(0x70)]
    [Source("login callbacks 1672D10 and 1672B20 set it on success and on failure, 167A470 clears it when a login starts")]
    public bool IsLoginDone;

    /// <summary>Result of the login as an EOS result code; 0 = success. Only meaningful once the login has finished.</summary>
    [FieldOffset(0x74)]
    [Source("login callbacks 1672D10 and 1672B20 store the EOS result, reset 1670BC0 sets 1")]
    public int LoginResult;

    /// <summary>The EOS part has failed or lost its login. Cleared when it is reset.</summary>
    [FieldOffset(0x78)]
    [Source("1670C30, 1672920 and 16760E0 set it, reset 1670BC0 clears it, 1670A70 reads it for the network checks")]
    public bool HasFailed;

    /// <summary>Kind of violation the anti-cheat client reported, as an EOS violation type; 0 = none.</summary>
    [FieldOffset(0x7C)]
    [Source("out value of EOS_AntiCheatClient_PollStatus in 1670C30")]
    public int ViolationType;

    [FieldOffset(0x80)]
    [Source("constructor 166E810, first member of the map at Peers")]
    public nint PeersAllocator;

    /// <summary>Players in the anti-cheat session, a map by session player.</summary>
    [FieldOffset(0x88)]
    [Source("1671AE0 looks a player up in it and adds missing ones")]
    public nint Peers;

    /// <summary>Number of players in the map.</summary>
    [FieldOffset(0x90)]
    [Source("166E3A0 tests it for an empty map")]
    public ulong PeerCount;

    /// <summary>Kind of multiplayer session that uses the anti-cheat session: 0 none, 1 team session, 2 game session.</summary>
    [FieldOffset(0x98)]
    [Source("1670AB0 sets it for the values 1 and 2 only; 14FC680 (CSSessionManager) uses 2, 15053D0 uses 1; 1670AF0 and 1674930 clear it")]
    public byte SessionType;

    /// <summary>Seconds until the session begun at login is ended again; 0 = not counting.</summary>
    [FieldOffset(0x9C)]
    [Source("1673E20 sets 20 after the session begins, 1670C30 counts it down and then calls 1674930")]
    public float SessionTimeRemaining;

    /// <summary>Error number of the EOS part, shown to the player; 0 = none.</summary>
    [FieldOffset(0xA0)]
    [Source("each failing step stores its own base number plus the EOS result (1672D10, 1671C50); DD0FE0 shows a message for it")]
    public int ErrorCode;

    /// <summary>Error number of a failed platform request such as the login ticket; 0 = none.</summary>
    [FieldOffset(0xA4)]
    [Source("1675D90 sets 1 to 3 at login, 1676270 15h to 17h at a renewal; 1580810 shows it with two digits")]
    public byte PlatformErrorCode;

    /// <summary>Failed attempts in a row to renew the login.</summary>
    [FieldOffset(0xA8)]
    [Source("167A000 log \"RequestEncryptedAppTicket Begin (RetryCount : %d)\", 1672FD0 clears it on success")]
    public int RenewalRetryCount;

    /// <summary>Seconds until the login renewal is tried again.</summary>
    [FieldOffset(0xAC)]
    [Source("16760E0 sets 20, 1670C30 counts it down and calls 167A000")]
    public float RenewalRetryTimer;

    /// <summary>Function that receives the log messages of EOS.</summary>
    [FieldOffset(0xE8)]
    [Source("constructor 166E810 stores the function object at B0 here, 16742E0 calls it")]
    public nint LogCallback;

    /// <summary>Random numbers for the security check messages.</summary>
    [FieldOffset(0xF0)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Number of entries in the list of security checks.</summary>
    [FieldOffset(0x260)]
    [Source("constructor 166E810 raises it for each entry of the list at 108")]
    public long SecurityCheckCount;
}
