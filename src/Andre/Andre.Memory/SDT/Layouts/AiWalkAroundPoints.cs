using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xB7A0. It has no vtable, so the game doesn't tell its name. Points the character wanders between, for AI Lua DecideWalkAroundPos.</summary>
[GameClass("NS_SPRJ::SprjAiThink+B7A0", Size = 0x238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct AiWalkAroundPoints
{
    [FieldOffset(0x0)]
    [Source("constructor 5C27D0")]
    public CSAiThink* AiThink;

    [FieldOffset(0x8)]
    [Source("constructor 5C27D0 builds it with 5C2820")]
    public AiWalkAroundArea Area;
}
