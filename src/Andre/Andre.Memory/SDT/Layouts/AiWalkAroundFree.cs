using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xB9D8. It has no vtable, so the game doesn't tell its name. Points the character wanders between freely.</summary>
[GameClass("NS_SPRJ::SprjAiThink+B9D8", Size = 0x230)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x230)]
public unsafe struct AiWalkAroundFree
{
    [FieldOffset(0x0)]
    [Source("constructor 5C2800 builds it with 5C2820")]
    public AiWalkAroundArea Area;
}
