using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>MenuJob</summary>
[GameClass("MenuJob", Vtable = 0x29F3928, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MenuJob
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
