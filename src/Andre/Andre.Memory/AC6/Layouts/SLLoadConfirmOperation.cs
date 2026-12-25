using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLLoadConfirmOperation</summary>
[GameClass("SaveLoad2::SLLoadConfirmOperation", Vtable = 0x419C060, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLLoadConfirmOperation
{
    [FieldOffset(0x0)]
    public SLConfirmOperation Base;
}
