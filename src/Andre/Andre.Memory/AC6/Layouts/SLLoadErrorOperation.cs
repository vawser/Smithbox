using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLLoadErrorOperation</summary>
[GameClass("SaveLoad2::SLLoadErrorOperation", Vtable = 0x419C0B8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLLoadErrorOperation
{
    [FieldOffset(0x0)]
    public SLErrorOperation Base;
}
