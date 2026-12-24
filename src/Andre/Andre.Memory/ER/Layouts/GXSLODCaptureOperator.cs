using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODCaptureOperator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODCaptureOperator", Vtable = 0x303BC28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXSLODCaptureOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    [FieldOffset(0x40)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_40;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x168)]
    public ulong Unk_168;
}
