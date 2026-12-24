using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetVelocityRecorder</summary>
[GameClass("CS::CSTargetVelocityRecorder", Vtable = 0x2BF9140, Size = 0xF50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF50)]
public unsafe struct CSTargetVelocityRecorder
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xF18)] public ulong Unk_F18;
    [FieldOffset(0xF20)] public float Unk_F20;
    [FieldOffset(0xF24)] public float Unk_F24;
    [FieldOffset(0xF28)] public float Unk_F28;
    [FieldOffset(0xF30)] public Vector4 Unk_F30;
}
