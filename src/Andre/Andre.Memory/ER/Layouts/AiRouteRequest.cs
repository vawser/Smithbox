using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xD9D8. It has no vtable, so the game doesn't tell its name. Where the AI wants to go.</summary>
[GameClass("CS::CSAiThink+D9D8", Size = 0x24)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct AiRouteRequest
{
    /// <summary>Kind of destination, -2 for none.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 2E3690 sets -2 and 2C5780 then asks for no path")]
    public int DestinationType;
}
