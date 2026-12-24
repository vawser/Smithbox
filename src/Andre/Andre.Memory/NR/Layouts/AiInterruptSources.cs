using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xC480. It has no vtable, so the game doesn't tell its name. Interrupts that are waiting for the next check.</summary>
[GameClass("CS::CSAiThink+C480")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12)]
public unsafe struct AiInterruptSources
{
    [FieldOffset(0x0)]
    [Source("2871A0 stores CSAiThink.TargetingSystem")]
    public CSTargetingSystem* TargetingSystem;

    [FieldOffset(0xE)]
    [Source("2891D0 sets it")]
    public bool IsInterruptHandled;

    [FieldOffset(0x11)]
    [Source("288DD0 sets it, 279290 turns it into an interrupt")]
    public bool IsLadderWaitRequested;
}
