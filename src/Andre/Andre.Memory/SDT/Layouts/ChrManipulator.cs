using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ChrManipulator</summary>
[GameClass("NS_SPRJ::ChrManipulator", Vtable = 0x29D2AE0, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct ChrManipulator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x90)]
    public Vector4 Unk_90;

    [FieldOffset(0xF4)]
    public byte Unk_F4;
}
