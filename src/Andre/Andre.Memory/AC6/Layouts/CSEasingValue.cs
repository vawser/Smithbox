using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEasingValue. A value that runs from a start to an end along a curve</summary>
[GameClass("CS::CSEasingValue", Vtable = 0x3B739F8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEasingValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How far the easing is, 0 to 1.</summary>
    [FieldOffset(0x8)]
    [Source("1750AD0 gives it to the curve function")]
    public float Progress;

    /// <summary>Which curve is used.</summary>
    [FieldOffset(0xC)]
    [Source("1750AD0 picks the curve function from a table by it")]
    public byte EaseType;

    /// <summary>Value at the start.</summary>
    [FieldOffset(0x1C)]
    [Source("1750AD0 returns it plus the curve's share of the way to EndValue")]
    public float StartValue;

    /// <summary>Value at the end.</summary>
    [FieldOffset(0x20)]
    [Source("1750AD0 takes StartValue off it and multiplies by the curve")]
    public float EndValue;
}
