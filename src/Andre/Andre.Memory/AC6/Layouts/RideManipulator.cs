using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::RideManipulator</summary>
[GameClass("CS::RideManipulator", Vtable = 0x37E0FA8, Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct RideManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;
}
