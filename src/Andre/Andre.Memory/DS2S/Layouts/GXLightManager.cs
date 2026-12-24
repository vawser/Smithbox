using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXLightManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXLightManager", Vtable = 0x11DF8F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXLightManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;
}
