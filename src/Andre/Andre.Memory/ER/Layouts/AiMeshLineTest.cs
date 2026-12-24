using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDA10. It has no vtable, so the game doesn't tell its name. Last test of the navmesh along a line.</summary>
[GameClass("CS::CSAiThink+DA10", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct AiMeshLineTest
{
    [FieldOffset(0x0)]
    [Source("constructor 2D7EE0")]
    public CSAiThink* AiThink;
}
