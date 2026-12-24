using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSTrophyPlatformImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp", Vtable = 0x29B1B98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public DLRunnable Base;
}
