using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0xB7A8. It has no vtable, so the game doesn't tell its name. Points a character wanders between.</summary>
[GameClass("NS_SPRJ::SprjAiThink+B7A8", Size = 0x228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct AiWalkAroundArea
{
    [FieldOffset(0x0)]
    [Source("constructor 5C2820")]
    public CSAiThink* AiThink;

    /// <summary>Number of points found.</summary>
    [FieldOffset(0x220)]
    [Source("constructor 5C2820 clears it behind the room for 64 entries of 8 bytes; 5C2B60")]
    public long PointCount;
}
