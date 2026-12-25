using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLNoFileErrorOperation</summary>
[GameClass("SaveLoad2::SLNoFileErrorOperation", Vtable = 0x419C0D8, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SLNoFileErrorOperation
{
    [FieldOffset(0x0)]
    public SLErrorOperation Base;
}
