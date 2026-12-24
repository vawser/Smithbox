using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiThink::CSIAiReplanningCtrlImpl. Its size isn't known: the struct ends at the last field found. Lets the replanning code restart the goals of the AI.</summary>
[GameClass("CS::CSAiThink::CSIAiReplanningCtrlImpl", Vtable = 0x2A055A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSIAiReplanningCtrlImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("CSAiThink constructor")]
    public CSAiThink* AiThink;
}
