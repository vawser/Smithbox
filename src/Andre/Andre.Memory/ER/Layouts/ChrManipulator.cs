using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrManipulator</summary>
[GameClass("CS::ChrManipulator", Vtable = 0x2A2E8F8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xA8)]
    [Source("3C81E0 stores the character")]
    public ChrIns* Owner;
}
