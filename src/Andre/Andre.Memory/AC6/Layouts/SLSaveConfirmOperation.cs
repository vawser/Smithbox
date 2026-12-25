using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSaveConfirmOperation</summary>
[GameClass("SaveLoad2::SLSaveConfirmOperation", Vtable = 0x419BAF0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLSaveConfirmOperation
{
    [FieldOffset(0x0)]
    public SLConfirmOperation Base;
}
