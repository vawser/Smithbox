using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrManipulator</summary>
[GameClass("CS::ChrManipulator", Vtable = 0x2C092D8, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xA8)]
    [Source("same use as in ER, function 3A2D30")]
    public ChrIns* Owner;
}
