using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAiModule. AI state other modules ask about</summary>
[GameClass("CS::CSChrAiModule", Vtable = 0x2C10AD0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrAiModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>The AI may walk off ledges for the moment.</summary>
    [FieldOffset(0x22)]
    [Source("same use as in ER, function 4246B0")]
    public bool IsFallPreventionPaused;

    /// <summary>Time in seconds left of the pause; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("function 425390 starts it at 1, counts it down and clears IsFallPreventionPaused")]
    public float FallPreventionPauseTime;
}
