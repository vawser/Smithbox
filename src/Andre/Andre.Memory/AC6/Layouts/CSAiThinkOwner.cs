using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSAiThinkOwner. What a CSAiThink sees of its character.</summary>
[GameClass("CS::CSAiThinkOwner", Vtable = 0x3785390, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSAiThinkOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 556E90 stores its argument, the ComManipulator that holds it")]
    public ComManipulator* Manipulator;

    /// <summary>Movement and animation control of the character.</summary>
    [FieldOffset(0x10)]
    [Source("713260 passes the character's object from +80 to 558560, which stores it; position and hit reads such as 5572C0 go through it")]
    public ChrCtrl* ChrCtrl;
}
