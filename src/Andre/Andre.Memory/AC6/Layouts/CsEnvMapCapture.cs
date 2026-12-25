using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CsEnvMapCapture</summary>
[GameClass("CS::CsEnvMapCapture", Vtable = 0x3A9E288, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CsEnvMapCapture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("139D580 container heap")]
    public nint Allocator;

    /// <summary>List of the environment map captures in progress.</summary>
    [FieldOffset(0x10)]
    [Source("139D580 makes the list head; 139D700 walks the list and destroys the entries")]
    public nint CaptureList;

    [FieldOffset(0x18)]
    [Source("139D580 list size")]
    public long CaptureCount;
}
