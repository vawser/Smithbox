using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjPostProcessManager</summary>
[GameClass("NS_SPRJ::SprjPostProcessManager", Vtable = 0x294DB58, Size = 0xCD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCD0)]
public unsafe struct SprjPostProcessManager
{
    [FieldOffset(0x0)]
    public GXPostProcessManager Base;
}
