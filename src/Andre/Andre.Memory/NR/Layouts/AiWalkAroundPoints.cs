using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xE958. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSAiThink+E958", Size = 0x338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x338)]
public unsafe struct AiWalkAroundPoints
{
    [FieldOffset(0x0)]
    [Source("constructor 2AA740")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("constructor 2AA740 builds it with 2AA790")]
    public AiWalkAroundArea Area;
}
