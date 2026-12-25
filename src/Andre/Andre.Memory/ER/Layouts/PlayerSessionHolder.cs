using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerSessionHolder. Holds the connection a player character belongs to</summary>
[GameClass("CS::PlayerSessionHolder", Vtable = 0x2BA4040, Size = 0x28)]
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
    [Source("inferred: 651140 calls CC8610 when there is no network player; CC8700 destroys it beside NetworkSession; the class is the only other kind of session")]
    public nint DebugSession;

    /// <summary>
    /// Connection to another player's game; null for none.<br/>
    /// Points to a CS::PlayerNetworkSession<br/>
    /// </summary>
    [FieldOffset(0x10)]
    [Source("CC8680 creates it and also makes it Session; CC8700 destroys it")]
    public nint NetworkSession;

    /// <summary>
    /// Connection that is used: network, debug or an empty one, never null.<br/>
    /// Points to a CS::PlayerSession<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("CC83C0 starts it with a shared PlayerNullSession, CC8680 sets it to NetworkSession; 5093F0 asks it for the player's ID")]
    public nint Session;
}
