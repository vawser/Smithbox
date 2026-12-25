using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MenuJob</summary>
[GameClass("CS::MenuJob", Vtable = 0x3871830, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MenuJob
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
