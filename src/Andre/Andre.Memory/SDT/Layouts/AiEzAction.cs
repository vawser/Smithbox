using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xB6E8. It has no vtable, so the game doesn't tell its name. An action that is asked for again until its time runs out.</summary>
[GameClass("NS_SPRJ::SprjAiThink+B6E8", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AiEzAction
{
    /// <summary>Seconds left.</summary>
    [FieldOffset(0x0)]
    [Source("AI Lua DoEzAction stores it (603590, 5B3050), 5B5630 counts it down")]
    public float RemainingTime;

    /// <summary>Action to ask for, -1 for none.</summary>
    [FieldOffset(0x4)]
    [Source("constructor 5B21F0 sets -1; AI Lua DoEzAction stores it (603590, 5B3050)")]
    public int ActionId;
}
