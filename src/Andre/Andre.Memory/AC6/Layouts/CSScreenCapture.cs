using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScreenCapture</summary>
[GameClass("CS::CSScreenCapture", Vtable = 0x3AA8340, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSScreenCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("102BB7 container heap")]
    public nint Allocator;

    /// <summary>List of the captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("13DE150 adds a CSScreenCaptureIns, 13DE250 takes it out")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("13DE150 adds 1, 13DE250 takes 1 off")]
    public long CaptureCount;
}
