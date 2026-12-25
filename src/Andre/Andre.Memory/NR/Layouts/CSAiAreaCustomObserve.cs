using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiAreaCustomObserve</summary>
[GameClass("CS::CSAiAreaCustomObserve", Vtable = 0x2BF83C8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSAiAreaCustomObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>AI target number the area is attached to.</summary>
    [FieldOffset(0x18)]
    [Source("2695B0 turns it into the character the area belongs to with 2723C0; 274150 measures from it; -2 for none")]
    public int OriginTarget;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x1C)]
    [Source("2695B0 turns it into the character that 274150 tests; -2 for none")]
    public int ObservedTarget;

    /// <summary>Side of the origin the area lies on, as AI direction type.</summary>
    [FieldOffset(0x20)]
    [Source("2695B0 passes it through 31A8C0, 274150 gives it to 277AA0, which turns the offset into that direction")]
    public int Direction;

    /// <summary>Height of the area in degrees.</summary>
    [FieldOffset(0x24)]
    [Source("274150 gives it to 2794C0 first, which refuses values above 180")]
    public float VerticalAngle;

    /// <summary>Width of the area in degrees.</summary>
    [FieldOffset(0x28)]
    [Source("274150 gives it to 2794C0 as the second angle")]
    public float HorizontalAngle;

    /// <summary>Reach of the area in metres.</summary>
    [FieldOffset(0x2C)]
    [Source("274150 says no when the observed target is farther away, height included")]
    public float Distance;
}
