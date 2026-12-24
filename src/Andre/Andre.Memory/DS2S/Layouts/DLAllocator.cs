using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>DLKR::DLAllocator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLAllocator", Vtable = 0x10C0688)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x348)]
public unsafe struct DLAllocator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public DLNonCopyable DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainLightMutex&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint DLLifecycleAdapter_DLPlainLightMutex;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    [FieldOffset(0x330)]
    public DLNonCopyable DLNonCopyable_330;
}
