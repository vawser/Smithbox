using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xC480. It has no vtable, so the game doesn't tell its name. Interrupts that are waiting for the next check.</summary>
[GameClass("CS::CSAiThink+C480")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x13)]
public unsafe struct AiInterruptSources
{
    [FieldOffset(0x0)]
    [Source("constructor stores CSAiThink.TargetingSystem")]
    public CSTargetingSystem* TargetingSystem;

    [FieldOffset(0xF)]
    [Source("2C8B30 sets it when a script took the interrupt, 2C6F90 clears it")]
    public bool IsInterruptHandled;

    [FieldOffset(0x12)]
    [Source("AI Lua RequestLadderWait; 2DA1F0 turns it into interrupt 53")]
    public bool IsLadderWaitRequested;
}
