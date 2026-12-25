using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x1E50. It has no vtable, so the game doesn't tell its name. Interrupts that are waiting for the next check.</summary>
[GameClass("CS::CSAiThink+1E50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct AiInterruptSources
{
    /// <summary>The targeting system of the AI.</summary>
    [FieldOffset(0x0)]
    [Source("560CD0 asks it about targets")]
    public CSTargetingSystem* TargetingSystem;

    [FieldOffset(0xF)]
    [Source("560F00 sets it when a script took the interrupt, 5615C0 clears it each frame")]
    public bool IsInterruptHandled;
}
