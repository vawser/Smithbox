using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationModifier</summary>
[GameClass("CS::CSFD4LocationModifier", Vtable = 0x2C90B58, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4LocationModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;
}
