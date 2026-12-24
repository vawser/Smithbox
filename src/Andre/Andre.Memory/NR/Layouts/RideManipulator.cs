using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::RideManipulator</summary>
[GameClass("CS::RideManipulator", Vtable = 0x2C0AE78, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct RideManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    [FieldOffset(0xC0)]
    public Vector4 Unk_C0;

    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
