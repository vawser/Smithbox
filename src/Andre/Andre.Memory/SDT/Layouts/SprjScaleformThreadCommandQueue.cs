using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformThreadCommandQueue</summary>
[GameClass("NS_SPRJ::SprjScaleformThreadCommandQueue", Vtable = 0x2BA4090, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjScaleformThreadCommandQueue
{
    [FieldOffset(0x0)]
    public SingleThreadCommandQueue Base;
}
