using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x8E10. It has no vtable, so the game doesn't tell its name. One character that stands in the way.</summary>
[GameClass("NS_SPRJ::SprjAiThink+8E10", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiNearbyCharacter
{
    /// <summary>The character; -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("5B3060 stores the handle of the character, 5B5900 sets -1")]
    public int Handle;

    [FieldOffset(0x10)]
    [Source("5B3060")]
    public Vector4 Position;
}
