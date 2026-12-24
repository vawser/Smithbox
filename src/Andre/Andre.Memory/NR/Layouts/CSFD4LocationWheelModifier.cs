using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationWheelModifier</summary>
[GameClass("CS::CSFD4LocationWheelModifier", Vtable = 0x2C90DD0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSFD4LocationWheelModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;
}
