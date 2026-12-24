using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationModifier</summary>
[GameClass("CS::CSFD4LocationModifier", Vtable = 0x2B72AC8, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSFD4LocationModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;
}
