using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x38C0. It has no vtable, so the game doesn't tell its name. Up to 4 map assets the script watches for breaking.</summary>
[GameClass("CS::CSAiThink+38C0", Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
public unsafe struct AiObjBreakObserver
{
    /// <summary>Number of watched objects.</summary>
    [FieldOffset(0x1D0)]
    [Source("55E000 sets 0, 5BF4191 walks that many entries")]
    public long ObjectCount;
}
