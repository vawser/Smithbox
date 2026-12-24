using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSScreenCapture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSScreenCapture", Vtable = 0x2C98A88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSScreenCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("D143B0 container heap")]
    public nint Allocator;

    /// <summary>List of the captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("D143B0 list head")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("D143B0 list size")]
    public long CaptureCount;
}
