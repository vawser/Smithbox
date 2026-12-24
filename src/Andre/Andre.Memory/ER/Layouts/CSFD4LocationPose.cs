using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationPose. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationPose", Vtable = 0x2B731F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4LocationPose
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x38)]
    public DLPlainConditionSignal DLPlainConditionSignal;
}
