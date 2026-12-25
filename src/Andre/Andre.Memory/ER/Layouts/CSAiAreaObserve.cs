using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAiAreaObserve. One area an AI script watches.</summary>
[GameClass("CS::CSAiAreaObserve", Vtable = 0x2A03C68, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSAiAreaObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number the script gave the area.</summary>
    [FieldOffset(0x8)]
    [Source("2B8FA0 searches it; AI Lua GetAreaObserveSlot returns it")]
    public byte Slot;

    /// <summary>A target is in the area.</summary>
    [FieldOffset(0x10)]
    [Source("2BAB10 stores the result of the check")]
    public bool IsInside;

    /// <summary>A target was in the area in the last frame.</summary>
    [FieldOffset(0x11)]
    [Source("2BAB10 copies IsInside before the check")]
    public bool WasInside;

    /// <summary>AI target number the area is attached to.</summary>
    [FieldOffset(0x18)]
    [Source("2BA9A0 turns it into the character the area belongs to with 2C2650 (AI target number); 2C3AD0 measures from it; -2 for none")]
    public int OriginTarget;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x1C)]
    [Source("2BA9A0 turns it into the character that 2C3AD0 tests; -2 for none")]
    public int ObservedTarget;

    /// <summary>Side of the origin the area lies on, as AI direction type.</summary>
    [FieldOffset(0x20)]
    [Source("2BA9A0 passes it through 363360, 2C3AD0 picks the direction by it")]
    public int Direction;

    /// <summary>Width of the area in degrees.</summary>
    [FieldOffset(0x24)]
    [Source("2C3AD0 takes half of it in degrees to each side of the direction")]
    public float Angle;

    /// <summary>Reach of the area in metres.</summary>
    [FieldOffset(0x28)]
    [Source("2C3AD0 says no when the observed target is farther away, height included")]
    public float Distance;
}
