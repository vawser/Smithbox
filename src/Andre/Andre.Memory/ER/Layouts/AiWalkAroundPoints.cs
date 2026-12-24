using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xE9E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSAiThink+E9E8", Size = 0x338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x338)]
public unsafe struct AiWalkAroundPoints
{
    [FieldOffset(0x0)]
    [Source("constructor 2ECCA0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("constructor 2ECCF0")]
    public AiWalkAroundArea Area;
}
