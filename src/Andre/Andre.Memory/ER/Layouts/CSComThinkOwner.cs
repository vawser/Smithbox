using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSComThinkOwner. Its size isn't known: the struct ends at the last field found. What a CSAiThink sees of its character.</summary>
[GameClass("CS::CSComThinkOwner", Vtable = 0x2A068A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSComThinkOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 2D3270 stores its argument, the ComManipulator that holds it")]
    public ComManipulator* Manipulator;

    [FieldOffset(0x10)]
    [Source("3CE000 stores ChrIns+58 here through 2D4B10")]
    public ChrCtrl* ChrCtrl;
}
