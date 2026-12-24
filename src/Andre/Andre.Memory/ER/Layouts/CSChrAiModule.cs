using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAiModule. AI state other modules ask about</summary>
[GameClass("CS::CSChrAiModule", Vtable = 0x2A39CA0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrAiModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The AI may walk off ledges for the moment.</summary>
    [FieldOffset(0x22)]
    [Source("inferred: function 435E10 sets it for a second, 461D40 skips the fall prevention with it")]
    public bool IsFallPreventionPaused;

    /// <summary>Time in seconds left of the pause; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("function 435E10 starts it at 1, counts it down and clears IsFallPreventionPaused")]
    public float FallPreventionPauseTime;
}
