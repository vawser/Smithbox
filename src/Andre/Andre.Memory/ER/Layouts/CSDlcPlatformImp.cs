using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDlcPlatformImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSDlcPlatformImp", Vtable = 0x2BDD908)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDlcPlatformImp
{
    [FieldOffset(0x0)] public DLRunnable Base;
}
