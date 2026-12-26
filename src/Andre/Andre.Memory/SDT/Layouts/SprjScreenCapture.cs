using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScreenCapture</summary>
[GameClass("NS_SPRJ::SprjScreenCapture", Vtable = 0x2B6C158, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjScreenCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("FC8A20 container heap")]
    public nint Allocator;

    /// <summary>List of the captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("FC8A20 list head")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("FC8A20 list size")]
    public long CaptureCount;
}
