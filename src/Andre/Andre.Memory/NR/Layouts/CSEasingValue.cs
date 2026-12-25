using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEasingValue. A value that runs from a start to an end along a curve</summary>
[GameClass("CS::CSEasingValue", Vtable = 0x2CDB4A8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEasingValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How far the easing is, 0 to 1.</summary>
    [FieldOffset(0x8)]
    [Source("FAAE10 gives it to the curve function")]
    public float Progress;

    /// <summary>Which curve is used.</summary>
    [FieldOffset(0xC)]
    [Source("FAAE10 picks the curve function from a table by it")]
    public byte EaseType;

    /// <summary>Extra number of the curve.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: FAAE10 gives it to the curve function as second number")]
    public float CurveParameter;

    /// <summary>Value at the start.</summary>
    [FieldOffset(0x1C)]
    [Source("FAAE10 returns it plus the curve's share of the way to EndValue")]
    public float StartValue;

    /// <summary>Value at the end.</summary>
    [FieldOffset(0x20)]
    [Source("FAAE10 returns it when the curve reaches 1")]
    public float EndValue;
}
