using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLOverwriteConfirmOperation</summary>
[GameClass("SaveLoad2::SLOverwriteConfirmOperation", Vtable = 0x419BB00, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLOverwriteConfirmOperation
{
    [FieldOffset(0x0)]
    public SLConfirmOperation Base;
}
