using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLIO::DLOutputStream. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLIO::DLOutputStream", Vtable = 0x27C5798)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DLOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLReferenceCountObject, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLReferenceCountObject;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;
}
