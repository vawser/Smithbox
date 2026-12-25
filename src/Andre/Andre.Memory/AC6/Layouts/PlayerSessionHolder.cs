using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::PlayerSessionHolder. Holds the connection a player character belongs to</summary>
[GameClass("CS::PlayerSessionHolder", Vtable = 0x3ADFEB0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct PlayerSessionHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Connection made up for debugging; null normally.</summary>
    [FieldOffset(0x8)]
    [Source("1515640 makes it and takes it as Session")]
    public nint DebugSession;

    /// <summary>Connection to another player's game; null for none.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 15153E0; B73270 uses it as the connection to another player")]
    public PlayerNetworkSession* NetworkSession;

    /// <summary>
    /// Connection that is used: network, debug or an empty one, never null.<br/>
    /// Points to a CS::PlayerSession<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor 15153E0 stores the empty connection of 1515560; B748E0 reads packets from it")]
    public nint Session;

    /// <summary>Number of the made-up player, -1 for none.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: 1515640 stores its argument together with DebugSession, 15153E0 starts it at -1")]
    public int DebugPlayerNo;
}
