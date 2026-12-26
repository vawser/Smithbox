using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiAreaObserve. An area around a target that an AI script watches.</summary>
[GameClass("NS_SPRJ::SprjAiAreaObserve", Vtable = 0x29457A0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjAiAreaObserve
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number the script gave the area.</summary>
    [FieldOffset(0x8)]
    [Source("59BE60 and the other makers search it; AI Lua IsInsideObserve (59E390) finds the area by it")]
    public byte Slot;

    /// <summary>1 area around a target, 2 map region, 3 sphere at a dummy point, 4 area at a dummy point.</summary>
    [FieldOffset(0xC)]
    [Source("59BE60 stores 1, 59C220 stores 2, 59C930 stores 3, 59C8C0 stores 4")]
    public int Kind;

    /// <summary>A target is in the area.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua IsInsideObserve (59E390) returns it")]
    public bool IsInside;

    /// <summary>A target was in the area in the last frame.</summary>
    [FieldOffset(0x11)]
    [Source("AI Lua GetInterruptStatus (59DE20) compares it with IsInside")]
    public bool WasInside;

    /// <summary>AI target number the area is attached to.</summary>
    [FieldOffset(0x18)]
    [Source("59C860 stores it, 59E300 turns it into a character with 6045E0; -2 for none")]
    public int OriginTarget;

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x1C)]
    [Source("59C860 stores it, 59E300 turns it into the character it tests; -2 for none")]
    public int ObservedTarget;

    /// <summary>Side of the origin the area lies on. 0 center, 1 front, 2 back, 3 left, 4 right, 5 to 8 front, back, left and right seen along the line to the watched target, 9 top. Center and top count as front here.</summary>
    [FieldOffset(0x20)]
    [Source("59C860 stores it, 59E300 turns it into a direction with 643480, 6063A0 tests with it; names of the values in 59EFA0 (AI_DIR_TYPE_CENTER, F, B, L, R, ToF, ToB, ToL, ToR, Top)")]
    public int Direction;

    /// <summary>Width of the area in degrees.</summary>
    [FieldOffset(0x24)]
    [Source("59E300 hands it to the test 6063A0; the debug picture 59CA30 draws it")]
    public float Angle;

    /// <summary>Reach of the area in metres.</summary>
    [FieldOffset(0x28)]
    [Source("59E300 hands it to the test 6063A0")]
    public float Distance;
}
