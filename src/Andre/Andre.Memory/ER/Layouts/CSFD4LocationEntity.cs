using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationEntity</summary>
[GameClass("CS::CSFD4LocationEntity", Vtable = 0x2B70BA8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSFD4LocationEntity
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;
}
