using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x8D90. It has no vtable, so the game doesn't tell its name. Last test of the navmesh along a line.</summary>
[GameClass("NS_SPRJ::SprjAiThink+8D90", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct AiMeshLineTest
{
    [FieldOffset(0x0)]
    [Source("constructor 5B1F80")]
    public CSAiThink* AiThink;
}
