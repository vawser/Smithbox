using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDD40. It has no vtable, so the game doesn't tell its name. Up to 4 map assets the script watches for breaking.</summary>
[GameClass("CS::CSAiThink+DD40", Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct AiObjBreakObserver
{
    /// <summary>Number of watched objects.</summary>
    [FieldOffset(0x190)]
    [Source("2DBAD0 raises it and asserts that it stays within 4")]
    public long ObjectCount;
}
