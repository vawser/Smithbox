using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CsPerformanceMarkerImp</summary>
[GameClass("CS::CsPerformanceMarkerImp", Vtable = 0x2CCB528, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CsPerformanceMarkerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;
}
