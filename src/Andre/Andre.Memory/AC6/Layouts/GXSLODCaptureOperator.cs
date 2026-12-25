using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODCaptureOperator</summary>
[GameClass("GXSR::GXSLODCaptureOperator", Vtable = 0x3F8EF60, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXSLODCaptureOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 while nothing is captured.</summary>
    [FieldOffset(0x8)]
    [Source("2534110 goes on to the capture steps only while it is 1; 25342A0 sets it back to 0 when the saving starts")]
    public int Phase;

    /// <summary>Step inside the phase, or how the last capture ended.</summary>
    [FieldOffset(0xC)]
    [Source("2534110 branches on it while Phase is 1: 1 calls the callback at 128, 2 starts saving with 25342A0, which sets 3, then 4 when it worked, and 5 or 6 when a callback failed")]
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
