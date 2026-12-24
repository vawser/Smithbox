using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSCheatEOSImp points to at 0x88. It has no vtable, so the game doesn't tell its name. A player in the anti-cheat session, as a node of the player map</summary>
[GameClass("CS::CSCheatEOSImp+88", Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct AntiCheatPeerNode
{
    /// <summary>Left child node.</summary>
    [FieldOffset(0x0)]
    [Source("F28910 goes there when the key is lower")]
    public nint Left;

    /// <summary>Parent node; that of the head node is the root.</summary>
    [FieldOffset(0x8)]
    [Source("F28910 starts at that of the head node")]
    public nint Parent;

    /// <summary>Right child node.</summary>
    [FieldOffset(0x10)]
    [Source("F28910 goes there when the key is higher")]
    public nint Right;

    /// <summary>Colour of the node in the tree.</summary>
    [FieldOffset(0x18)]
    [Source("set when F28910 inserts the node")]
    public byte Color;

    /// <summary>True on the head node only.</summary>
    [FieldOffset(0x19)]
    [Source("F28910, F29650 and F2A060 stop at a node that has it")]
    public bool IsNil;

    /// <summary>Key of the map: the session player this entry belongs to.</summary>
    [FieldOffset(0x20)]
    [Source("F28910 compares it while searching")]
    public ulong SessionPlayer;

    /// <summary>Number by which the anti-cheat client knows the player.</summary>
    [FieldOffset(0x28)]
    [Source("F28910 stores the session player here too; passed to the register, unregister and receive calls of the anti-cheat")]
    public ulong PeerHandle;

    /// <summary>EOS product user ID of the player as text: 32 characters and an end mark.</summary>
    [FieldOffset(0x30)]
    [Source("F2BD60 copies 21h bytes of the received join message into it")]
    public fixed byte UserId[33];

    /// <summary>inferred: seconds spent waiting for the authentication of the player; -1 when it is complete.</summary>
    [FieldOffset(0x54)]
    [Source("F28710 sets -1 when the remote part is complete, F2BD60 sets 0 if it was negative; nothing found that counts it")]
    public float AuthTimer;

    /// <summary>Authentication of the player: 0 = invalid, 1 = local part complete, 2 = remote part complete.</summary>
    [FieldOffset(0x58)]
    [Source("F28714 and F28865 store the status the anti-cheat reports")]
    public int AuthStatus;

    /// <summary>Which sessions the player shares with this one: 1 team session, 2 expedition session.</summary>
    [FieldOffset(0x5C)]
    [Source("F28910 adds a flag, F29650 removes one and deletes the entry at 0")]
    public byte SessionFlags;

    /// <summary>The player is registered with the anti-cheat client.</summary>
    [FieldOffset(0x5D)]
    [Source("F2BD60 sets it after RegisterPeer, F2A060 and F2AC00 test it before they unregister")]
    public bool IsRegistered;
}
