using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiChrDmyObserveArea. An area fixed to a dummy point of the AI's character, from AI Lua AddObserveChrDmyArea.</summary>
[GameClass("NS_SPRJ::SprjAiChrDmyObserveArea", Vtable = 0x2945800, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjAiChrDmyObserveArea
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

    /// <summary>AI target number that is looked for in the area.</summary>
    [FieldOffset(0x18)]
    [Source("59C8C0 stores it, 606710 turns it into the character it tests with 6045E0; -2 for none")]
    public int ObservedTarget;

    /// <summary>Height of the area in degrees.</summary>
    [FieldOffset(0x1C)]
    [Source("605EE0 takes half of it in degrees against the up and down part of the offset")]
    public float VerticalAngle;

    /// <summary>Width of the area in degrees.</summary>
    [FieldOffset(0x20)]
    [Source("605EE0 takes half of it in degrees against the ground part of the offset")]
    public float HorizontalAngle;

    /// <summary>Reach of the area in metres, measured from its tip.</summary>
    [FieldOffset(0x24)]
    [Source("605EE0 says no when the target is farther from the tip of the area")]
    public float Distance;

    /// <summary>How far the tip of the area lies behind the dummy point, in metres.</summary>
    [FieldOffset(0x28)]
    [Source("605EE0 moves the start point back by it along the direction and says no when the target is not farther away than it")]
    public float TipOffset;

    /// <summary>Dummy point the area is attached to.</summary>
    [FieldOffset(0x2C)]
    [Source("59E3D0 hands it to 606710, which asks the character for the place of that dummy point")]
    public byte DmyPolyId;
}
