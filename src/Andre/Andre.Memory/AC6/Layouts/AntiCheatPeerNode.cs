using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSCheatEOS points to at 0x88. It has no vtable, so the game doesn't tell its name. A player in the anti-cheat session, as a node of the player map.</summary>
[GameClass("CS::CSCheatEOS+88", Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct AntiCheatPeerNode
{
    /// <summary>Left child node.</summary>
    [FieldOffset(0x0)]
    [Source("166E3A0")]
    public nint Left;

    /// <summary>Parent node; that of the head node is the root.</summary>
    [FieldOffset(0x8)]
    [Source("1678200 starts at that of the head node")]
    public nint Parent;

    /// <summary>Right child node.</summary>
    [FieldOffset(0x10)]
    [Source("1678200 goes there when the key is higher")]
    public nint Right;

    /// <summary>Colour of the node in the tree.</summary>
    [FieldOffset(0x18)]
    [Source("node of the same map")]
    public byte Color;

    /// <summary>True on the head node only.</summary>
    [FieldOffset(0x19)]
    [Source("1678200 stops at a node that has it")]
    public bool IsNil;

    /// <summary>Key of the map: the session player this entry belongs to.</summary>
    [FieldOffset(0x20)]
    [Source("1678200 compares it with the player it looks for")]
    public ulong SessionPlayer;

    /// <summary>Number by which the anti-cheat client knows the player.</summary>
    [FieldOffset(0x28)]
    [Source("167A880 and 1677BB0 pass it to the anti-cheat calls")]
    public ulong PeerHandle;

    /// <summary>EOS product user ID of the player as text: 32 characters and an end mark.</summary>
    [FieldOffset(0x30)]
    [Source("16773B0 compares it with the ID in the received join message")]
    public fixed byte UserId[33];

    /// <summary>Seconds spent waiting for the player's authentication; -1 when nothing is awaited.</summary>
    [FieldOffset(0x54)]
    [Source("167A880 counts it up and compares it with 20, 1676590 sets -1 when the authentication is through")]
    public float AuthTimer;

    /// <summary>Number of the security check the player is at.</summary>
    [FieldOffset(0x61)]
    [Source("16773B0 picks the check to send with it, 1679250 raises it after a result")]
    public byte SecurityCheckIndex;
}
