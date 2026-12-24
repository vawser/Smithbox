using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xC628. It has no vtable, so the game doesn't tell its name. Raises an interrupt when a target leaves a distance or an angle.</summary>
[GameClass("CS::CSAiThink+C628", Size = 0x310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct AiOutOfRangeWatcher
{
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 28BD30")]
    public CSAiThink* AiThink;
}
