using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetSearchSys. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetSearchSys", Vtable = 0x2C04F98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTargetSearchSys
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public Vector4 Unk_10;
}
