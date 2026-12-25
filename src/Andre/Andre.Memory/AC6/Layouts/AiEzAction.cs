using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x4390. It has no vtable, so the game doesn't tell its name. An action that is asked for again until its time runs out.</summary>
[GameClass("CS::CSAiThink+4390", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AiEzAction
{
    /// <summary>Seconds left; 0 for none, below 0 for no time limit.</summary>
    [FieldOffset(0x0)]
    [Source("561B90 counts it down")]
    public float RemainingTime;

    [FieldOffset(0x4)]
    [Source("561B90 gives it to 5238D0 as an attack; -1 for none")]
    public int ActionId;
}
