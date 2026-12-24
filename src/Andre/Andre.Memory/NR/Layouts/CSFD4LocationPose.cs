using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationPose. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationPose", Vtable = 0x2C90E50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFD4LocationPose
{
    [FieldOffset(0x0)] public DLReferenceCountObject Base;
}
