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

    /// <summary>Position the rider aims at</summary>
    [FieldOffset(0xC0)]
    [Source("3BF8C0 stores the answer of virtual 1B0 of the rider's manipulator, the same function as in ER")]
    public Vector4 RiderAimPosition;

    /// <summary>Not named yet. Seen: compared with 0; returned by 3BEC80 virtual CS::RideManipulator[E0]; set to 0.</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
