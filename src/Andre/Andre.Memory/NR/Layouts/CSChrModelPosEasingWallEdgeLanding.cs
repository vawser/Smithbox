using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelPosEasingWallEdgeLanding</summary>
[GameClass("CS::CSChrModelPosEasingWallEdgeLanding", Vtable = 0x2C0B270, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrModelPosEasingWallEdgeLanding
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint EasingValue;
}
