using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEzDraw</summary>
[GameClass("NS_SPRJ::SprjEzDraw", Vtable = 0x295B7E0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjEzDraw
{
    [FieldOffset(0x0)]
    public FD4HkEzDraw Base;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;
}
