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

    [FieldOffset(0x8)]
    public float Unk_8;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSTargetVelocityRecorder+C).</summary>
    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSTargetVelocityRecorder+2C).</summary>
    [FieldOffset(0x2C)]
    public float Unk_2C;

    [FieldOffset(0x3C)]
    public float Unk_3C;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (shufps a calculation with CS::CSTargetVelocityRecorder+40).</summary>
    [FieldOffset(0x40)]
    public Vector4 Unk_40;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (shufps a calculation with CS::CSTargetVelocityRecorder+50).</summary>
    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    /// <summary>Not named yet. Seen: compared with F0h; shl 4; sub a calculation with CS::CSTargetVelocityRecorder+F18.</summary>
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
