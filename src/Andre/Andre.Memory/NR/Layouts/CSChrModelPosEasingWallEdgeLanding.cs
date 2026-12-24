using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelPosEasingWallEdgeLanding</summary>
[GameClass("CS::CSChrModelPosEasingWallEdgeLanding", Vtable = 0x2C0B270, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrModelPosEasingWallEdgeLanding
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public Vector4 Unk_20;
    [FieldOffset(0x34)] public byte Unk_34;
    [FieldOffset(0x40)] public Vector4 Unk_40;

    /// <summary>vtable of an embedded CS::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x50)] public nint EasingValue;
    [FieldOffset(0x58)] public float Unk_58;
}
