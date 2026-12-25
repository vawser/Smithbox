using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x4670. It has no vtable, so the game doesn't tell its name. Points a character wanders between.</summary>
[GameClass("CS::CSAiThink+4670", Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct AiWalkAroundArea
{
    [FieldOffset(0x0)]
    [Source("58D3C0 reads the character through it")]
    public CSAiThink* AiThink;

    /// <summary>Point on the ground the character walks to.</summary>
    [FieldOffset(0x10)]
    [Source("58DCE0 copies one of the points here")]
    public Vector2 CurrentPoint;

    /// <summary>Number of points to choose from.</summary>
    [FieldOffset(0x220)]
    [Source("58DCE0 picks a random number below it")]
    public long PointCount;
}
