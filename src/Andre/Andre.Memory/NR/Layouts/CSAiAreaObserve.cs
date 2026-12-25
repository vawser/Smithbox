using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiAreaObserve</summary>
[GameClass("CS::CSAiAreaObserve", Vtable = 0x2BF83A0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSAiAreaObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>AI target number the area is attached to.</summary>
    [FieldOffset(0x18)]
    [Source("2696A0 turns it into the character the area belongs to with 2723C0 (AI target number), 273A80 measures from it; -2 for none")]
    public int OriginTarget;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x1C)]
    [Source("2696A0 turns it into the character that 273A80 tests; -2 for none")]
    public int ObservedTarget;

    /// <summary>Side of the origin the area lies on, as AI direction type.</summary>
    [FieldOffset(0x20)]
    [Source("2696A0 passes it through 31A8C0, 273A80 picks the direction by it")]
    public int Direction;

    /// <summary>Width of the area in degrees.</summary>
    [FieldOffset(0x24)]
    [Source("7108E45, a part of 273A80, takes half of it in degrees to each side of the direction")]
    public float Angle;

    /// <summary>Reach of the area in metres.</summary>
    [FieldOffset(0x28)]
    [Source("273A80 says no when the observed target is farther away, height included")]
    public float Distance;
}
