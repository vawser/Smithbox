using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetVelocityRecorder</summary>
[GameClass("CS::CSTargetVelocityRecorder", Vtable = 0x2BF9140, Size = 0xF50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF50)]
public unsafe struct CSTargetVelocityRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: shl 4.</summary>
    [FieldOffset(0xF18)]
    public ulong Unk_F18;

    [FieldOffset(0xF20)]
    [Source("same use as in ER, function 3C74F0")]
    public Vector4 PreviousPosition;

    /// <summary>Position in this frame.</summary>
    [FieldOffset(0xF30)]
    [Source("3C74F0 and 3E2EF0 write it together with F20")]
    public Vector4 Position;

    /// <summary>Movement of the last frame times 1000, not metres per second: the code divides by at most 0.001 s.</summary>
    [FieldOffset(0xF40)]
    [Source("same use as in ER, function 3C74F0")]
    public Vector4 Velocity;
}
