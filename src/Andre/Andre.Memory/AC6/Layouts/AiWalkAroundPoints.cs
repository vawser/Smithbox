using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x4438. It has no vtable, so the game doesn't tell its name. Points of a map area a character wanders between.</summary>
[GameClass("CS::CSAiThink+4438", Size = 0x238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct AiWalkAroundPoints
{
    [FieldOffset(0x8)]
    [Source("58D230 clears it as such")]
    public AiWalkAroundArea Area;
}
