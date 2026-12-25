using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3498. It has no vtable, so the game doesn't tell its name. A map point an AI keeps for itself, as a target.</summary>
[GameClass("CS::CSAiThink+3498", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiReservedPoint
{
    /// <summary>The point; null for none.</summary>
    [FieldOffset(0x8)]
    [Source("52C810 asks it for position and rotation with 155D6B0 and 155D4B0")]
    public nint Point;

    /// <summary>Handle of the point; -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("set to -1 when the point is given up (524B90, 527ED0, 522BF0)")]
    public long PointHandle;
}
