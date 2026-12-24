using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLKR::DLRunnable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLRunnable", Vtable = 0x12CAF30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLRunnable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSingleSignal&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint DLLifecycleAdapter_DLPlainSingleSignal;
}
