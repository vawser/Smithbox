using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSessionQos</summary>
[GameClass("CS::CSSessionQos", Vtable = 0x2CA2360, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSSessionQos
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public FD4Time FD4Time;
    [FieldOffset(0x20)] public Vector4 Unk_20;
}
