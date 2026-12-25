using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAiModule. AI state other modules ask about</summary>
[GameClass("CS::CSChrAiModule", Vtable = 0x2A39CA0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrAiModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +7B8 (UInt64); returned by 4354D0; passed as xmm0 to 4354D0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x20)]
    public byte Unk_20;

    /// <summary>The AI may walk off ledges for the moment.</summary>
    [FieldOffset(0x22)]
    [Source("inferred: function 435E10 sets it for a second, 461D40 skips the fall prevention with it")]
    public bool IsFallPreventionPaused;

    /// <summary>Time in seconds left of the pause; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("function 435E10 starts it at 1, counts it down and clears IsFallPreventionPaused")]
    public float FallPreventionPauseTime;
}
