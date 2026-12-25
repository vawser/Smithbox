using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSComThinkOwner. What a CSAiThink sees of its character.</summary>
[GameClass("CS::CSComThinkOwner", Vtable = 0x2BF9860, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSComThinkOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 281CE0 stores its argument, 3A3C60 passes the ComManipulator that holds it")]
    public ComManipulator* Manipulator;

    /// <summary>Movement control of the character.</summary>
    [FieldOffset(0x10)]
    [Source("3A4110 stores the ChrCtrl of its character here through 283470")]
    public ChrCtrl* ChrCtrl;
}
