using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDCC0. It has no vtable, so the game doesn't tell its name. Up to 4 map assets the script watches for breaking.</summary>
[GameClass("CS::CSAiThink+DCC0", Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct AiObjBreakObserver
{
    /// <summary>Number of watched objects.</summary>
    [FieldOffset(0x190)]
    [Source("constructor 286AC0 sets it to 0")]
    public long ObjectCount;
}
