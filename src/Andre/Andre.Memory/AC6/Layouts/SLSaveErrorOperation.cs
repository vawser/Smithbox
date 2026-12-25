using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSaveErrorOperation</summary>
[GameClass("SaveLoad2::SLSaveErrorOperation", Vtable = 0x419BEC0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLSaveErrorOperation
{
    [FieldOffset(0x0)]
    public SLErrorOperation Base;
}
