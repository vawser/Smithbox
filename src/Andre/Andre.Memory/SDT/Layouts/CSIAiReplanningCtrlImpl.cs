using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiThink::CSIAiReplanningCtrlImpl. Its size isn't known: the struct ends at the last field found. Lets the replanning code restart the goals of the AI.</summary>
[GameClass("NS_SPRJ::SprjAiThink::CSIAiReplanningCtrlImpl", Vtable = 0x2960370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSIAiReplanningCtrlImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("SprjAiThink constructor 5FFEC0")]
    public CSAiThink* AiThink;
}
