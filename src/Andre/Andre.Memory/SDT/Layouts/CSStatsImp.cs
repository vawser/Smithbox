using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSStatsImp</summary>
[GameClass("NS_SPRJ::CSStatsImp", Vtable = 0x2BCAD68, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSStatsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a NS_SPRJ::CSStatsPlatformImp</summary>
    [FieldOffset(0x8)]
    public nint StatsPlatformImp;
}
