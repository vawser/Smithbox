using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9170. It has no vtable, so the game doesn't tell its name. Takes events that are meant for the AI.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9170", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AiEventReceiver
{
    [FieldOffset(0x0)]
    [Source("constructor 5A5630; 5A5650 checks it, text m_pAiThink")]
    public CSAiThink* AiThink;
}
