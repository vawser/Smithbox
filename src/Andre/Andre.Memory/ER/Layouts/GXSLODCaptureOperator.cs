using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODCaptureOperator</summary>
[GameClass("GXSR::GXSLODCaptureOperator", Vtable = 0x303BC28, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXSLODCaptureOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 while nothing is captured.</summary>
    [FieldOffset(0x8)]
    [Source("1B70180 calls 1 and 2 busy; 1B701F0 sets it to 0 at the end")]
    public int Phase;

    /// <summary>Step inside the phase, or how the last capture ended.</summary>
    [FieldOffset(0xC)]
    [Source("1B701F0 sets 3 before saving, 4 when it worked, and 5 or 6 when a callback failed")]
    public int Step;

    [FieldOffset(0x10)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x40)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_40;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20; tested for 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;
}
