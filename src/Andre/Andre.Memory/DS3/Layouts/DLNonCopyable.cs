using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLUT::DLNonCopyable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUT::DLNonCopyable", Vtable = 0x276AE90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLNonCopyable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
