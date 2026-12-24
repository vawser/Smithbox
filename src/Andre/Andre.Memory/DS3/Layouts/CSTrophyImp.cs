using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSTrophyImp</summary>
[GameClass("NS_SPRJ::CSTrophyImp", Vtable = 0x29B19D0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSTrophyPlatformImp_forSteam* TrophyPlatformImp_forSteam;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
