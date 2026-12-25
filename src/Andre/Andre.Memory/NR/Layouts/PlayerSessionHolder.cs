using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerSessionHolder. Holds the connection a player character belongs to</summary>
[GameClass("CS::PlayerSessionHolder", Vtable = 0x2CA4A50, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct PlayerSessionHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Connection made up for debugging; null normally.<br/>
    /// Points to a CS::PlayerDebugSession<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("inferred: E0C180 creates it and also makes it Session; the class is the only other kind of session")]
    public nint DebugSession;

    /// <summary>Connection to another player's game; null for none.</summary>
    [FieldOffset(0x10)]
    [Source("E0C1E0 creates it and also makes it Session")]
    public PlayerNetworkSession* NetworkSession;

    /// <summary>
    /// Connection that is used: network, debug or an empty one, never null.<br/>
    /// Points to a CS::PlayerSession<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("E0BFA0 starts it with the shared empty one (E0C0B0); getter 66E600 of the player returns it, 675D20 asks it whether it is connected")]
    public nint Session;

    /// <summary>Number of the made-up player, -1 for none.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: E0C180 stores its argument together with DebugSession, E0BFA0 starts it at -1")]
    public int DebugPlayerNo;
}
