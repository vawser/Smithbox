using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xEC90. It has no vtable, so the game doesn't tell its name. Points a character wanders between.</summary>
[GameClass("CS::CSAiThink+EC90", Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct AiWalkAroundArea
{
    [FieldOffset(0x0)]
    [Source("constructor 2AA770")]
    public CSAiThink* AiThink;

    /// <summary>Point the character walks to.</summary>
    [FieldOffset(0x8)]
    [Source("2AB690 copies a random or a given point here")]
    public Vector3 CurrentPoint;

    /// <summary>Number of points to choose from.</summary>
    [FieldOffset(0x320)]
    [Source("2AB690 picks an index below it")]
    public long PointCount;
}
