using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLNoSpaceConfirmOperation</summary>
[GameClass("SaveLoad2::SLNoSpaceConfirmOperation", Vtable = 0x419BF40, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLNoSpaceConfirmOperation
{
    [FieldOffset(0x0)]
    public SLConfirmOperation Base;
}
