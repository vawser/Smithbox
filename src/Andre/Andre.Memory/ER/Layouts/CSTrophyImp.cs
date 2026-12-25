using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTrophyImp</summary>
[GameClass("CS::CSTrophyImp", Vtable = 0x2BFCBD0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that talks to the trophy service of the platform.</summary>
    [FieldOffset(0x8)]
    [Source("E75480 creates it, E75280 and E75460 pass their work on to it")]
    public CSTrophyPlatformImp* PlatformImp;
}
