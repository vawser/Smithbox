using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformMemory</summary>
[GameClass("CS::CSScaleformMemory", Vtable = 0x2BBED80, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScaleformMemory
{
    [FieldOffset(0x0)]
    public SysAllocMalloc Base;
}
