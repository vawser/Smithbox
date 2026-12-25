using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFixedPosTarget</summary>
[GameClass("CS::CSFixedPosTarget", Vtable = 0x377DD98, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFixedPosTarget
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSFixedPosTarget+18).</summary>
    [FieldOffset(0x18)]
    public float Unk_18;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSFixedPosTarget+1C).</summary>
    [FieldOffset(0x1C)]
    public float Unk_1C;

    /// <summary>Not named yet. Seen: returned by 519BA0 virtual CS::CSFixedPosTarget[190]; copied to another object.</summary>
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    /// <summary>Not named yet. Seen: returned by 51A7C0 virtual CS::CSFixedPosTarget[1D0]; set to 0.</summary>
    [FieldOffset(0x30)]
    public float Unk_30;
}
