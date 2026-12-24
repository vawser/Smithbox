using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetVelocityRecorder</summary>
[GameClass("CS::CSTargetVelocityRecorder", Vtable = 0x2A07148, Size = 0xF50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF50)]
public unsafe struct CSTargetVelocityRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF18)]
    public ulong Unk_F18;

    [FieldOffset(0xF20)]
    [Source("2DBDE0 moves Position here")]
    public Vector4 PreviousPosition;

    [FieldOffset(0xF30)]
    [Source("2DBDE0")]
    public Vector4 Position;

    /// <summary>Movement of the last frame times 1000, not metres per second: the code divides by at most 0.001 s.</summary>
    [FieldOffset(0xF40)]
    [Source("2DBDE0: difference of the two positions divided by the smaller of the frame time and 0.001")]
    public Vector4 Velocity;
}
