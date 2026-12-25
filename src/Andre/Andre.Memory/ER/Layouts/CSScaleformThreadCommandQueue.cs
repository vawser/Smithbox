using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScaleformThreadCommandQueue</summary>
[GameClass("CS::CSScaleformThreadCommandQueue", Vtable = 0x2BC23F8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSScaleformThreadCommandQueue
{
    [FieldOffset(0x0)]
    public SingleThreadCommandQueue Base;
}
