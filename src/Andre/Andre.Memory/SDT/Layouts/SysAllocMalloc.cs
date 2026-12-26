using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>Scaleform::SysAllocMalloc</summary>
[GameClass("Scaleform::SysAllocMalloc", Vtable = 0x29729E0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SysAllocMalloc
{
    [FieldOffset(0x0)]
    public SysAllocBase_SingletonSupport_SysAllocMalloc_SysAlloc Base;
}
