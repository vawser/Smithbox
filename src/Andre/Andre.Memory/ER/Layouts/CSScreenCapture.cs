using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSScreenCapture</summary>
[GameClass("CS::CSScreenCapture", Vtable = 0x2B861F0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScreenCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("BD3C00 container heap")]
    public nint Allocator;

    /// <summary>List of the captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("BD3C00 list head")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("BD3C00 list size")]
    public long CaptureCount;
}
