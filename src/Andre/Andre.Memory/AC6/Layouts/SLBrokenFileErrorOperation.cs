using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLBrokenFileErrorOperation</summary>
[GameClass("SaveLoad2::SLBrokenFileErrorOperation", Vtable = 0x419C0C8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLBrokenFileErrorOperation
{
    [FieldOffset(0x0)]
    public SLErrorOperation Base;
}
