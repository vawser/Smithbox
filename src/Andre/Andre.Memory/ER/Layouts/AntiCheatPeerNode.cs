using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSCheatEOSImp points to at 0x88. It has no vtable, so the game doesn't tell its name. A player in the anti-cheat session, as a node of the player map.</summary>
[GameClass("CS::CSCheatEOSImp+88", Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct AntiCheatPeerNode
{
    /// <summary>Left child node.</summary>
    [FieldOffset(0x0)]
    [Source("std::map node")]
    public nint Left;

    /// <summary>Parent node.</summary>
    [FieldOffset(0x8)]
    [Source("std::map node; the head's is the root")]
    public nint Parent;

    /// <summary>Right child node.</summary>
    [FieldOffset(0x10)]
    [Source("std::map node")]
    public nint Right;

    /// <summary>Colour of the node in the tree.</summary>
    [FieldOffset(0x18)]
    [Source("std::map node")]
    public byte Color;

    /// <summary>True on the head node only.</summary>
    [FieldOffset(0x19)]
    [Source("std::map node")]
    public bool IsNil;

    /// <summary>The session player this entry belongs to.</summary>
    [FieldOffset(0x20)]
    [Source("key of the map, compared by _JoinUser DE7E20")]
    public ulong SessionPlayer;

    /// <summary>Number by which the anti-cheat client knows the player.</summary>
    [FieldOffset(0x28)]
    [Source("passed to the anti-cheat calls as the peer handle")]
    public ulong PeerHandle;

    /// <summary>EOS product user ID of the player as text: 32 characters and an end mark.</summary>
    [FieldOffset(0x30)]
    [Source("EOS user ID text received from the player")]
    public fixed byte UserId[33];

    /// <summary>Seconds spent waiting for the player's authentication; -1 when it is complete.</summary>
    [FieldOffset(0x54)]
    [Source("counted up by the update and compared with 120, -1 once RemoteAuthComplete")]
    public float AuthTimer;

    /// <summary>Seconds since the player was added, while the security check result is awaited; -1 when it is done.</summary>
    [FieldOffset(0x58)]
    [Source("0 when DE5910 adds the player, counted up by DE1930 to 20, set to -1 by DE19A0")]
    public float SecurityCheckTimer;

    /// <summary>A security check request from this player has been received and answered.</summary>
    [FieldOffset(0x5C)]
    [Source("DE9BA0 sets it when it sends the result back for the player's request")]
    public bool IsSecurityCheckAnswered;

    /// <summary>Authentication of the player: 0 = invalid, 1 = local part complete, 2 = remote part complete.</summary>
    [FieldOffset(0x60)]
    [Source("stored by the PeerAuthStatusChanged callback, texts in DE5370")]
    public int AuthStatus;

    /// <summary>Random bytes sent with the security check request.</summary>
    [FieldOffset(0x64)]
    [Source("DE5910 fills it with random bytes, sent in the request message")]
    public fixed byte SecurityCheckData[42];

    /// <summary>Number of bytes used in the security check data.</summary>
    [FieldOffset(0x8E)]
    [Source("DE5910 draws 33 to 41")]
    public byte SecurityCheckDataLength;
}
