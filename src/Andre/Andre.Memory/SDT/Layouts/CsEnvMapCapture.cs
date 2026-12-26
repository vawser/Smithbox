using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsEnvMapCapture</summary>
[GameClass("NS_SPRJ::CsEnvMapCapture", Vtable = 0x2B68D80, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CsEnvMapCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("FB8A50 container heap")]
    public nint Allocator;

    /// <summary>List of the environment map captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("FB8A50 list head")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("FB8A50 list size")]
    public long CaptureCount;
}
