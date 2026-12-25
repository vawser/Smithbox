using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>Scaleform::SysAllocMalloc</summary>
[GameClass("Scaleform::SysAllocMalloc", Vtable = 0x29CDF08, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SysAllocMalloc
{
    [FieldOffset(0x0)]
    public SysAllocBase_SingletonSupport_SysAllocMalloc_SysAlloc Base;
}
