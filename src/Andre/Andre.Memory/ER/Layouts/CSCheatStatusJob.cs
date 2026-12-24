using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCheatStatusJob. Sends the cheat status to the game server.</summary>
[GameClass("CS::CSCheatStatusJob", Vtable = 0x2B3BED0, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSCheatStatusJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x80)]
    [Source("1DE1EC0 clears it, the send call fills it")]
    public nint Request;
}
