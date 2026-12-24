using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTestUserNameManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTestUserNameManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x82)]
public unsafe struct CSTestUserNameManager
{
    [FieldOffset(0x0)] public Vector4 Unk_0;
    [FieldOffset(0x41)] public Vector4 Unk_41;
    [FieldOffset(0x51)] public Vector4 Unk_51;
    [FieldOffset(0x61)] public Vector4 Unk_61;
    [FieldOffset(0x71)] public Vector4 Unk_71;
    [FieldOffset(0x81)] public byte Unk_81;
}
