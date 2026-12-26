using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerSessionHolder. Holds the connection a player character belongs to</summary>
[GameClass("NS_SPRJ::PlayerSessionHolder", Vtable = 0x2B862F8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct PlayerSessionHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Connection made up for debugging; null normally.<br/>
    /// Points to a NS_SPRJ::PlayerDebugSession<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("1062010 creates it and uses it as Session; 10620F0 deletes it")]
    public nint DebugSession;

    /// <summary>
    /// Connection to another player's game; null for none.<br/>
    /// Points to a NS_SPRJ::PlayerNetworkSession<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("1062080 creates it and uses it as Session; 10620F0 deletes it")]
    public nint NetworkSession;

    /// <summary>
    /// Connection that is used: network, debug or an empty one, never null.<br/>
    /// Points to a NS_SPRJ::PlayerSession<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor 1061D90 stores the empty PlayerNullSession (1061F20)")]
    public nint Session;
}
