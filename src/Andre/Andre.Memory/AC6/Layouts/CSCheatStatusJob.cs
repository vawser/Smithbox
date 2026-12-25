using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCheatStatusJob. Sends the cheat status to the game server.</summary>
[GameClass("CS::CSCheatStatusJob", Vtable = 0x3A11B68, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSCheatStatusJob
{
    [FieldOffset(0x0)]
    public ServerRequestJob Base;

    /// <summary>The running request.</summary>
    [FieldOffset(0x88)]
    [Source("constructor 116CEC0 creates it, 116D000 starts it with the server client")]
    public nint Request;
}
