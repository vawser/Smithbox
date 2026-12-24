using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CsEnvMapCapture</summary>
[GameClass("CS::CsEnvMapCapture", Vtable = 0x2B82FB0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CsEnvMapCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("BB2DA0 container heap")]
    public nint Allocator;

    /// <summary>List of the environment map captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("BB2DA0 list head")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("BB2DA0 list size")]
    public long CaptureCount;
}
