using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CsPerformanceMarkerImp</summary>
[GameClass("CS::CsPerformanceMarkerImp", Vtable = 0x2BE8470, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CsPerformanceMarkerImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;
}
