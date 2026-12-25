using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTrophyImp</summary>
[GameClass("CS::CSTrophyImp", Vtable = 0x3B6ED88, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The part that talks to the achievement service of the platform.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 17431F0, 1743410 calls it")]
    public CSTrophyPlatformImp* PlatformImp;
}
