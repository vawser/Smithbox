using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAdhocDrawImp</summary>
[GameClass("CS::CSAdhocDrawImp", Vtable = 0x2B825C0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAdhocDrawImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSAdhocTextScreen* AdhocTextScreen;
}
