using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3350. It has no vtable, so the game doesn't tell its name. Last test of the navmesh along a line.</summary>
[GameClass("CS::CSAiThink+3350", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct AiMeshLineTest
{
    [FieldOffset(0x0)]
    [Source("constructor 55DD50")]
    public CSAiThink* AiThink;
}
