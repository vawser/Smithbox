using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xEFD0. It has no vtable, so the game doesn't tell its name. The patrol route of a character.</summary>
[GameClass("CS::CSAiThink+EFD0", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct AiMoveRoute
{
    [FieldOffset(0x0)]
    [Source("same use as in ER, constructor 26CCF0")]
    public CSAiThink* AiThink;

    /// <summary>Head of the list of route points.</summary>
    [FieldOffset(0x10)]
    [Source("31B7B0 walks it to a point")]
    public nint PointsHead;

    /// <summary>Number of route points.</summary>
    [FieldOffset(0x18)]
    [Source("31B7B0 checks the index against it")]
    public long PointCount;
}
