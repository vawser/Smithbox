using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformMemory</summary>
[GameClass("NS_SPRJ::SprjScaleformMemory", Vtable = 0x2B9FD58, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjScaleformMemory
{
    [FieldOffset(0x0)]
    public SysAllocMalloc Base;
}
