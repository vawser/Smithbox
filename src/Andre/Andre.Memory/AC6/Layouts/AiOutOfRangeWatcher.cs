using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x1FF8. It has no vtable, so the game doesn't tell its name. Raises an interrupt when a target leaves a distance or an angle.</summary>
[GameClass("CS::CSAiThink+1FF8", Size = 0x310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct AiOutOfRangeWatcher
{
    [FieldOffset(0x0)]
    [Source("constructor 566840")]
    public CSAiThink* AiThink;
}
