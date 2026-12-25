using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3820. It has no vtable, so the game doesn't tell its name. Watches one map asset for breaking.</summary>
[GameClass("CS::CSAiThink+3820", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct AiAssetBreakWatch
{
    /// <summary>Handle in the last frame.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 55E010 sets -1; same use as Handle")]
    public long PreviousHandle;

    /// <summary>Handle of the asset; -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 55E010 sets -1; 561800 stores the asset it found")]
    public long Handle;

    [FieldOffset(0x20)]
    [Source("560E60 raises interrupt 36 for it")]
    public bool IsPartlyBroken;

    [FieldOffset(0x21)]
    [Source("560E60 raises interrupt 37 for it")]
    public bool HasBroken;

    [FieldOffset(0x60)]
    [Source("constructor 55E010 builds it")]
    public CSFixedPosTarget Target;
}
