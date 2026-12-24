using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCheatStatusJob. Its size isn't known: the struct ends at the last field found. Sends the cheat status to the game server</summary>
[GameClass("CS::CSCheatStatusJob", Vtable = 0x2C70DE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSCheatStatusJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x70)]
    [Source("AF15E0 passes it to the send call")]
    public nint Request;
}
