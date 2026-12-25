using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSTargetVelocityRecorder. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTargetVelocityRecorder")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSTargetVelocityRecorder
{
    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSTargetVelocityRecorder+0); passed as r8 to virtual 48 of CS::CSTargetVelocityRecorder.</summary>
    [FieldOffset(0x0)]
    public float Unk_0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSTargetVelocityRecorder+4).</summary>
    [FieldOffset(0x4)]
    public float Unk_4;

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
}
