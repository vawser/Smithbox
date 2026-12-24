using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDlcPlatformImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSDlcPlatformImp", Vtable = 0x2BB5AD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDlcPlatformImp
{
    [FieldOffset(0x0)]
    public DLRunnable Base;
}
