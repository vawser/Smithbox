using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLRunnable</summary>
[GameClass("DLKR::DLRunnable", Vtable = 0x283EB28, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLRunnable
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainSingleSignal&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLLifecycleAdapter_DLPlainSingleSignal;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public DLNonCopyable DLNonCopyable;
}
