using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::RideManipulator</summary>
[GameClass("CS::RideManipulator", Vtable = 0x2A31128, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct RideManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Position the rider aims at</summary>
    [FieldOffset(0xC0)]
    [Source("3E09E0 stores the answer of virtual 198 of the rider's manipulator, the one NetAIManipulator answers with its aim position")]
    public Vector4 RiderAimPosition;

    /// <summary>Not named yet. Seen: compared with 0; returned by 3E03C0 virtual CS::RideManipulator[B0]; returned by 3E0220 virtual CS::RideManipulator[188].</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
