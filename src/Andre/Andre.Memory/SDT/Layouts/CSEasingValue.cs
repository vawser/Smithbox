using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEasingValue. A value that runs from a start to an end along a curve</summary>
[GameClass("NS_SPRJ::CSEasingValue", Vtable = 0x2BCD4C0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSEasingValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>How far the easing is, 0 to 1.</summary>
    [FieldOffset(0x8)]
    [Source("debug menu 11A2820 gives it to the curve function")]
    public float Progress;

    /// <summary>Which curve is used.</summary>
    [FieldOffset(0xC)]
    [Source("11A2820 picks the curve function from a table by it (11A1680)")]
    public byte EaseType;

    /// <summary>Extra number of the curve.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 11A2820 and 11A24D0 give it to the curve function as extra number; 1 at first")]
    public int CurveParameter;

    /// <summary>Input at which the easing starts.</summary>
    [FieldOffset(0x14)]
    [Source("11A24D0 and the debug menu 11A2820 make the input value from it, InputEnd and Progress")]
    public float InputStart;

    /// <summary>Input at which the easing ends.</summary>
    [FieldOffset(0x18)]
    [Source("11A24D0 and the debug menu 11A2820")]
    public float InputEnd;

    /// <summary>Value at the start.</summary>
    [FieldOffset(0x1C)]
    [Source("11A24D0 and the output line of the debug menu 11A2820")]
    public float StartValue;

    /// <summary>Value at the end.</summary>
    [FieldOffset(0x20)]
    [Source("11A24D0 and the output line of the debug menu 11A2820")]
    public float EndValue;
}
