using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PadManipulator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::PadManipulator", Vtable = 0x2C0A628)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1DA)]
public unsafe struct PadManipulator
{
    [FieldOffset(0x0)] public ChrManipulator Base;
    [FieldOffset(0xD0)] public Vector4 Unk_D0;
    [FieldOffset(0x1C4)] public ushort Unk_1C4;
    [FieldOffset(0x1D9)] public byte Unk_1D9;
}
