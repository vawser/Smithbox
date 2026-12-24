using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPostProcessManager</summary>
[GameClass("NS_SPRJ::SprjPostProcessManager", Vtable = 0x2B52A28, Size = 0xB30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB30)]
public unsafe struct SprjPostProcessManager
{
    [FieldOffset(0x0)]
    public GXPostProcessManager Base;
}
