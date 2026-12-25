using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrFallModule. How long and how far the character has been falling</summary>
[GameClass("CS::CSChrFallModule", Vtable = 0x2C12068, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrFallModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; compared with 0; tested for 0.</summary>
    [FieldOffset(0x10)]
    public nint Unk_10;

    /// <summary>Time in seconds the falling character has hung on something without landing.</summary>
    [FieldOffset(0x18)]
    [Source("function 4422A0 adds the frame time while IsStuck is set; env 315 IsHamariFallDeath compares it with a limit")]
    public float StuckTime;

    /// <summary>The falling character hangs on something this frame.</summary>
    [FieldOffset(0x1C)]
    [Source("function 4422A0 counts StuckTime only while it is set")]
    public bool IsStuck;

    /// <summary>The fall counts as 10000 m high, so landing kills.</summary>
    [FieldOffset(0x1D)]
    [Source("getter 442070 returns 10000 when set")]
    public bool IsFallHeightOverridden;

    /// <summary>The current animation doesn't count as falling.</summary>
    [FieldOffset(0x1E)]
    [Source("time act event 0 type 51 sets it, 442160 then answers that the character isn't falling")]
    public bool IsFallingDisabled;
}
