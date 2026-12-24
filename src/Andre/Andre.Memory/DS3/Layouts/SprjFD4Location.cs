using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFD4LocationImp</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp", Vtable = 0x294C7D8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjFD4Location
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjFD4Location_8* Unk_8;

    /// <summary>vtable of an embedded DLUT::DLLifecycleAdapter&lt;DLKR::DLPlainAdaptiveMutex&lt;-1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint DLLifecycleAdapter_DLPlainAdaptiveMutex_1;

    [FieldOffset(0x48)]
    public nint Unk_48;
}
