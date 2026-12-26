using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjComThinkOwner. What a SprjAiThink sees of its character.</summary>
[GameClass("NS_SPRJ::SprjComThinkOwner", Vtable = 0x2947AD0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjComThinkOwner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 5A8D00 stores its argument")]
    public ComManipulator* Manipulator;

    [FieldOffset(0x10)]
    [Source("5AA850 stores it; debug name m_pChrCtrl")]
    public ChrCtrl* ChrCtrl;
}
